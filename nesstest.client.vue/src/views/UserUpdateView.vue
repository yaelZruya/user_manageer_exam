<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useApi } from '../composables/useApi'
import { useModalDialog } from '../composables/useModalDialog'
import ModalComponent from '../components/shared/ModalComponent.vue' // הוסף את הקומפוננטה

const route = useRoute()
const router = useRouter()
const { getUserById, createUser, updateUser, resetUserPassword, getRoles } = useApi()
const { modalConfig, showOkMessage, showYesNoMessage } = useModalDialog()

// Form fields
const userName = ref('')
const userIdIL = ref('')
const userPhone = ref('')
const userEmail = ref('')
const positionCode = ref<number | null>(null)
const isActive = ref(false)

// Touched fields (for showing validation only after user interacted)
const touched = ref({
  userName: false,
  userIdIL: false,
  userPhone: false,
  userEmail: false
})

// Validation errors
const errors = ref<string[]>([])
const showErrors = ref(false)

// Roles list
const roles = ref<{ code: number; description: string }[]>([])

const userId = ref(route.params.id as string)
const isCreating = ref(userId.value === 'new')

// Validation computed properties
const isUserNameValid = computed(() => {
  return userName.value.trim().length >= 2
})

const isUserIdILValid = computed(() => {
  return userIdIL.value.trim().length >= 5 && /^\d+$/.test(userIdIL.value.trim())
})

const isUserPhoneValid = computed(() => {
  return userPhone.value.trim().length >= 9 && /^[0-9-]+$/.test(userPhone.value.trim())
})

const isUserEmailValid = computed(() => {
  const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/
  return emailRegex.test(userEmail.value.trim())
})

const isPositionCodeValid = computed(() => {
  return positionCode.value !== null && positionCode.value > 0
})

// Get field class based on validation
const getFieldClass = (fieldName: keyof typeof touched.value, isValid: boolean) => {
  if (!touched.value[fieldName]) return ''
  return isValid ? 'field-valid' : 'field-invalid'
}

// Mark field as touched
const markTouched = (fieldName: keyof typeof touched.value) => {
  touched.value[fieldName] = true
}

// Load roles and user if editing
onMounted(async () => {
  // Load roles
  const rolesRes = await getRoles()
  if (rolesRes.success && rolesRes.data) {
    roles.value = rolesRes.data
  } else {
    await showOkMessage('שגיאה', 'לא ניתן לטעון את רשימת התפקידים', 'סגור')
  }

  // Load user for editing
  if (!isCreating.value) {
    const res = await getUserById(userId.value)
    if (res.success && res.data) {
      const u = res.data
      userName.value = u.username
      userIdIL.value = u.id
      userPhone.value = u.phone
      userEmail.value = u.email
      positionCode.value = u.role?.code ? Number(u.role.code) : null
      isActive.value = u.isActive
    } else {
      await showOkMessage('שגיאה', 'לא ניתן לטעון את פרטי המשתמש', 'סגור')
      router.push({ name: 'UserList' })
    }
  }
})

// Validate all fields
const validateForm = () => {
  const validationErrors: string[] = []
  
  // Mark all as touched
  Object.keys(touched.value).forEach(key => {
    touched.value[key as keyof typeof touched.value] = true
  })

  if (!isUserNameValid.value) {
    validationErrors.push('שם המשתמש חייב להכיל לפחות 2 תווים')
  }
  
  if (!isUserIdILValid.value) {
    validationErrors.push('תעודת זהות חייבת להכיל לפחות 5 ספרות')
  }
  
  if (!isUserPhoneValid.value) {
    validationErrors.push('מספר טלפון לא תקין')
  }
  
  if (!isUserEmailValid.value) {
    validationErrors.push('כתובת דוא"ל לא תקינה')
  }
  
  if (!isPositionCodeValid.value) {
    validationErrors.push('יש לבחור תפקיד')
  }

  return validationErrors
}

// Save (create or update)
const save = async () => {
  const validationErrors = validateForm()
  
  if (validationErrors.length > 0) {
    errors.value = validationErrors
    showErrors.value = true
    // Scroll to top to show errors
    window.scrollTo({ top: 0, behavior: 'smooth' })
    return
  }

  showErrors.value = false
  errors.value = []

  const payload = {
    id: userIdIL.value,
    username: userName.value,
    phone: userPhone.value,
    email: userEmail.value,
    RoleId: Number(positionCode.value),
    isActive: isActive.value
  }

  try {
    if (isCreating.value) {
      const result = await createUser(payload)
      if (result.success) {
        await showOkMessage('הצלחה', 'משתמש נוצר בהצלחה!', 'אישור')
        router.push({ name: 'UserList' })
      } else {
        await showOkMessage('שגיאה', result.message || 'אירעה שגיאה ביצירת המשתמש', 'סגור')
      }
    } else {
      const result = await updateUser(userId.value, payload)
      if (result.success) {
        await showOkMessage('הצלחה', 'משתמש עודכן בהצלחה!', 'אישור')
        router.push({ name: 'UserList' })
      } else {
        await showOkMessage('שגיאה', result.message || 'אירעה שגיאה בעדכון המשתמש', 'סגור')
      }
    }
  } catch (err) {
    console.error(err)
    await showOkMessage('שגיאה', 'אירעה שגיאה בשמירה. אנא נסה שנית', 'סגור')
  }
}

// Reset password
const resetPassword = async () => {
  if (isCreating.value) return
  
  const confirmed = await showYesNoMessage(
    'אישור איפוס סיסמה',
    'האם אתה בטוח שברצונך לאפס את הסיסמה של המשתמש?',
    'כן, אפס',
    'ביטול'
  )
  
  if (!confirmed) return
  
  try {
    const result = await resetUserPassword(userIdIL.value)
    if (result.success) {
      await showOkMessage('הצלחה', 'הסיסמה אופסה בהצלחה!', 'אישור')
    } else {
      await showOkMessage('שגיאה', result.message || 'אירעה שגיאה באיפוס הסיסמה', 'סגור')
    }
  } catch (err) {
    console.error(err)
    await showOkMessage('שגיאה', 'אירעה שגיאה באיפוס הסיסמה. אנא נסה שנית', 'סגור')
  }
}
</script>

<template>
  <div>
    <!-- Modal Dialog Component -->
    <ModalComponent 
      :is-visible="modalConfig.isVisible"
      :title="modalConfig.title"
      :message="modalConfig.message"
      :template="modalConfig.template"
      :yes-title="modalConfig.yesTitle"
      :no-title="modalConfig.noTitle"
      :on-yes="modalConfig.onYes"
      :on-no="modalConfig.onNo"
      @close="modalConfig.isVisible = false"
    />

    <section class="bradcrumbs row bgColorStyle2">
      <ul class="centerWidth">
        <li><a href="#" class="pathway"><span>משתמשים</span></a><span class="divider">/</span></li>
        <li><a href="#" class="pathway"><span>פרטי משתמש</span></a><span class="divider">/</span></li>
        <li><span>{{ isCreating ? 'הוספת משתמש חדש' : 'עדכון משתמש' }}</span></li>
      </ul>
    </section>

    <section class="managment row bgColorStyle2">
      <form class="formStyle addNew-detils" @submit.prevent="save">
        <div class="container">
          <div class="col-md-12"><h2 class="headdingColor1">פרטי משתמש</h2></div>
          
          <!-- Error Messages -->
          <div v-if="showErrors && errors.length > 0" class="col-md-12 validation-errors">
            <div class="error-box">
              <strong>אנא תקן את השגיאות הבאות:</strong>
              <ul>
                <li v-for="(error, index) in errors" :key="index">{{ error }}</li>
              </ul>
            </div>
          </div>

          <div class="user-formContainer col-md-12">
            <fieldset>
              <div class="col-md-6 col-sm-12">
                <label for="userName">שם משתמש *</label>
                <input 
                  id="userName" 
                  type="text" 
                  v-model="userName"
                  @blur="markTouched('userName')"
                  :class="getFieldClass('userName', isUserNameValid)"
                >
              </div>
              
              <div class="col-md-6 col-sm-12">
                <label for="userID-IL">תעודת זהות *</label>
                <input 
                  id="userID-IL" 
                  type="text" 
                  v-model="userIdIL" 
                  :readonly="!isCreating"
                  @blur="markTouched('userIdIL')"
                  :class="getFieldClass('userIdIL', isUserIdILValid)"
                >
              </div>
              
              <div class="col-md-6 col-sm-12">
                <label for="userPhone">טלפון *</label>
                <input 
                  id="userPhone" 
                  type="text" 
                  v-model="userPhone"
                  @blur="markTouched('userPhone')"
                  :class="getFieldClass('userPhone', isUserPhoneValid)"
                >
              </div>
              
              <div class="col-md-6 col-sm-12">
                <label for="userEmail">דוא"ל *</label>
                <input 
                  id="userEmail" 
                  type="text" 
                  v-model="userEmail"
                  @blur="markTouched('userEmail')"
                  :class="getFieldClass('userEmail', isUserEmailValid)"
                >
              </div>
              
              <div class="col-md-6 col-sm-12">
                <label for="positionName">תפקיד *</label>
                <select 
                  id="positionName" 
                  class="positionsList" 
                  v-model.number="positionCode"
                >
                  <option :value="null" disabled>בחר מהרשימה</option>
                  <option v-for="role in roles" :key="role.code" :value="role.code">
                    {{ role.description }}
                  </option>
                </select>
              </div>
              
              <div class="col-md-6 col-sm-12">
                <label for="isActive">פעיל</label>
                <input id="isActive" type="checkbox" v-model="isActive" />
              </div>
            </fieldset>
          </div>
        </div>
        
        <div class="managmentButtons row">
          <div class="container">
            <button id="btnSave" type="submit" class="saveButton2 buttonStyle2">שמירה</button>
            <button type="button" class="clearButton buttonStyle" @click="resetPassword" :disabled="isCreating">אפס סיסמה</button>
          </div>
        </div>
      </form>
    </section>
  </div>
</template>

<style scoped>
/* Validation styles */
.field-valid {
  border: 2px solid #4caf50 !important;
  background-color: #f1f8f4 !important;
}

.field-invalid {
  border: 2px solid #f44336 !important;
  background-color: #fef5f5 !important;
}

.validation-errors {
  margin-bottom: 20px;
}

.error-box {
  background-color: #ffebee;
  border: 1px solid #f44336;
  border-radius: 4px;
  padding: 15px;
  color: #c62828;
}

.error-box strong {
  display: block;
  margin-bottom: 10px;
  font-size: 16px;
}

.error-box ul {
  margin: 0;
  padding-right: 20px;
  list-style-type: disc;
}

.error-box li {
  margin: 5px 0;
  font-size: 14px;
}

/* Smooth transitions */
input, select {
  transition: border-color 0.3s ease, background-color 0.3s ease;
}
</style>
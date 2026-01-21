<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useApi } from '../composables/useApi'

const router = useRouter()
const { getUsers, searchUsers } = useApi()

// State
const users = ref<any[]>([])
const userName = ref('')
const positionName = ref('')

// Load all users initially
const loadUsers = async () => {
  const response = await getUsers()
  if (response.success) users.value = response.data
  else console.error('Failed to load users:', response.message)
}

// Search function
const search = async () => {
  const response = await searchUsers({ userName: userName.value, positionName: positionName.value })
  if (response.success) users.value = response.data
  else console.error('Search failed:', response.message)
}

// Add new user
const addUser = () => {
  router.push({ name: 'UserUpdate', params: { id: 'new' } }) // ID = 'new' מציין יצירה
}

// Edit existing user
const editUser = (id: string) => {
  router.push({ name: 'UserUpdate', params: { id } })
}

onMounted(() => {
  loadUsers()
})
</script>

<template>
  <div>
    <section class="bradcrumbs row bgColorStyle2">
      <ul class="centerWidth">
        <li>
          <a href="#" class="pathway"><span>משתמשים</span></a>
          <span class="divider">/</span>
        </li>
        <li>
          <span>ניהול משתמשים</span>
        </li>
      </ul>
    </section>
    <section class="managment row bgColorStyle2">
      <div class="container">
        <div class="col-md-12"><h2 class="headdingColor1">ניהול משתמשים</h2></div>
        <div class="formContainer col-md-6 col-sm-10 col-xs-12">
          <form class="formStyle searchForm" @submit.prevent="search">
            <fieldset>
              <div class="col-md-4">
                <label for="userName">שם משתמש</label>
                <input id="userName" type="text" v-model="userName">
              </div>
              <div class="col-md-4">
                <label for="positionName">תפקיד</label>
                <input id="positionName" type="text" v-model="positionName">
              </div>
              <div class="col-md-2">
                <button type="submit" class="searcButton buttonStyle">חיפוש</button>
              </div>
            </fieldset>
          </form>
        </div>
        <div class="newUser-Container col-md-6 col-sm-2 col-xs-12">
          <div class="newUser-inner">
            <button id="AddUser" class="add-newUser bgColorStyle3" @click="addUser">
              <i class="fa fa-plus" aria-hidden="true"></i>
            </button>
            <span>הוספת משתמש חדש</span>
          </div>
        </div>
      </div>
    </section>

    <main id="mainSection" class="MainContainer centerWidth">
      <div class="modalTable-inner boederBg">
        <table class="tableStyle1" title="טבלת משתמשים" id="UserTable">
          <thead>
            <tr>
              <th>
                מספר זהות
                <button class="sortTableBy" title="מיין עמודת מספר זהות" @click="sortBy('id')">
                  <i class="fa fa-sort-desc" aria-hidden="true"></i>
                </button>
              </th>
              <th>שם משתמש</th>
              <th>תפקיד</th>
              <th>תאריך יצירה</th>
              <th class="btnContainer">פעיל</th>
              <th class="btnContainer">עדכון</th>
            </tr>
          </thead>
          <tbody>
              <tr v-for="user in users" :key="user.id">
              <td data-th="מספר זהות">{{ user.id }}</td>
              <td data-th="שם משתמש">{{ user.username }}</td>
              <td data-th="תפקיד">{{ user.role.description }}</td>
              <td data-th="תאריך יצירה">
                <span class="date">{{ new Date(user.createDate).toLocaleDateString() }}</span>
              </td>
              <td data-th="פעיל" class="btnContainer">{{ user.isActive ? 'כן' : 'לא' }}</td>
              <td data-th="עדכון" class="btnContainer">
                <button type="button" class="editButton" @click="editUser(user.id)">
                  <i class="fa fa-pencil" aria-hidden="true"></i>
                </button>
              </td>
            </tr>
        </tbody>
        </table>
      </div>
    </main>
  </div>
</template>

<style scoped>
</style>
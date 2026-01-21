<script setup lang="ts">
interface ModalProps {
  isVisible: boolean
  title: string
  message?: string
  template?: string
  yesTitle: string
  noTitle?: string
  onYes?: () => void
  onNo?: () => void
}

const props = withDefaults(defineProps<ModalProps>(), {
  isVisible: false,
  title: '',
  message: '',
  template: '',
  yesTitle: 'אישור',
  noTitle: 'ביטול'
})

const emit = defineEmits<{
  close: []
  yes: []
  no: []
}>()

const handleYes = () => {
  if (props.onYes) {
    props.onYes()
  } else {
    emit('yes')
  }
}

const handleNo = () => {
  if (props.onNo) {
    props.onNo()
  } else {
    emit('no')
  }
}

const handleBackdropClick = (event: Event) => {
  if (event.target === event.currentTarget) {
    emit('close')
  }
}
</script>

<template>
  <div v-if="isVisible" class="modal-backdrop" @click="handleBackdropClick">
    <div class="modal-dialog" role="dialog" aria-modal="true">
      <div class="modal-content">
        <div class="modal-header">
          <h4 class="modal-title">{{ title }}</h4>
          <button 
            type="button" 
            class="close" 
            aria-label="Close"
            @click="$emit('close')"
          >
            <span aria-hidden="true">&times;</span>
          </button>
        </div>
        
        <div class="modal-body">
          <div v-if="message" v-html="message"></div>
          <div v-if="template" v-html="template"></div>
        </div>
        
        <div class="modal-footer">
          <button 
            v-if="yesTitle" 
            type="button" 
            class="btn btn-primary"
            @click="handleYes"
          >
            {{ yesTitle }}
          </button>
          <button 
            v-if="noTitle" 
            type="button" 
            class="btn btn-default"
            @click="handleNo"
          >
            {{ noTitle }}
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.modal-backdrop {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background-color: rgba(0, 0, 0, 0.5);
  z-index: 1050;
  display: flex;
  align-items: center;
  justify-content: center;
}

.modal-dialog {
  max-width: 500px;
  width: 90%;
  max-height: 90%;
  background: white;
  border-radius: 4px;
  overflow: hidden;
}

.modal-content {
  background: white;
}

.modal-header {
  padding: 15px;
  border-bottom: 1px solid #e5e5e5;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.modal-title {
  margin: 0;
  font-size: 18px;
}

.close {
  background: none;
  border: none;
  font-size: 24px;
  cursor: pointer;
  padding: 0;
  margin: 0;
}

.modal-body {
  padding: 15px;
  max-height: 60vh;
  overflow-y: auto;
}

.modal-footer {
  padding: 15px;
  border-top: 1px solid #e5e5e5;
  display: flex;
  justify-content: flex-end;
  gap: 10px;
}

.btn {
  padding: 6px 12px;
  border: 1px solid transparent;
  border-radius: 4px;
  cursor: pointer;
  font-size: 14px;
}

.btn-primary {
  background-color: #337ab7;
  border-color: #2e6da4;
  color: white;
}

.btn-default {
  background-color: #fff;
  border-color: #ccc;
  color: #333;
}

.btn:hover {
  opacity: 0.9;
}
</style>
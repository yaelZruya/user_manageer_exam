<script setup lang="ts">
import { RouterView } from 'vue-router'
import HeaderComponent from './components/shared/HeaderComponent.vue'
import LoaderComponent from './components/loader/LoaderComponent.vue'
import ModalComponent from './components/shared/ModalComponent.vue'
import { useModalDialog } from './composables/useModalDialog'

const title = 'app'
const { modalConfig } = useModalDialog()
</script>

<template>
  <HeaderComponent />
  <RouterView />
  <LoaderComponent />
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
</template>

<style scoped>
/*:host {
  max-width: 1280px;
  padding: 2rem;
  text-align: center;
}

th, td {
  padding-left: 1rem;
  padding-right: 1rem;
}

table {
  margin: 0 auto;
}
*/
</style>

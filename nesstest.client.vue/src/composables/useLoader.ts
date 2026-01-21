import { ref, computed } from 'vue'

// Global state for the loader
const loaderState = ref({
  show: false
})

// Language state (similar to Angular service)
const language = ref<any>(null)

export const useLoader = () => {
  const isLoading = computed(() => loaderState.value.show)
  
  const setLanguage = (lang: any) => {
    language.value = lang
  }
  
  const getLanguage = () => {
    return language.value
  }
  
  const show = () => {
    loaderState.value.show = true
  }
  
  const hide = () => {
    loaderState.value.show = false
  }
  
  return {
    isLoading,
    show,
    hide,
    setLanguage,
    getLanguage
  }
}

// Export a global loader state interface for TypeScript
export interface LoaderState {
  show: boolean
}
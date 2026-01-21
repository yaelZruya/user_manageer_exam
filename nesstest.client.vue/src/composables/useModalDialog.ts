import { ref } from 'vue'

interface ModalConfig {
  title: string
  message?: string
  template?: string
  yesTitle: string
  noTitle?: string
  isVisible: boolean
  onYes?: () => void
  onNo?: () => void
}

export const useModalDialog = () => {
  const modalConfig = ref<ModalConfig>({
    title: '',
    message: '',
    template: '',
    yesTitle: '',
    noTitle: '',
    isVisible: false
  })

  const modalResult = ref<boolean | null>(null)

  // Show Yes/No confirmation dialog
  const showYesNoMessage = (
    title: string = '', 
    msg: string = '', 
    btnYesText: string = 'כן', 
    btnNoText: string = 'לא'
  ): Promise<boolean> => {
    return new Promise((resolve) => {
      modalConfig.value = {
        title,
        message: msg,
        yesTitle: btnYesText,
        noTitle: btnNoText,
        isVisible: true,
        template: ''
      }

      // Store the resolve function to call later
      const handleResult = (result: boolean) => {
        modalConfig.value.isVisible = false
        modalResult.value = result
        resolve(result)
      }

      // Expose the handler for the component to use
      modalConfig.value.onYes = () => handleResult(true)
      modalConfig.value.onNo = () => handleResult(false)
    })
  }

  // Show OK message dialog
  const showOkMessage = (
    title: string = '', 
    msg: string = '', 
    btnYesText: string = 'אישור'
  ): Promise<boolean> => {
    return showYesNoMessage(title, msg, btnYesText, '')
  }

  // Show custom template dialog
  const showCustomMessage = (
    title: string = '', 
    template: string = '', 
    btnYesText: string = 'אישור'
  ): Promise<boolean> => {
    return new Promise((resolve) => {
      modalConfig.value = {
        title,
        template,
        yesTitle: btnYesText,
        noTitle: '',
        message: '',
        isVisible: true
      }

      const handleResult = (result: boolean) => {
        modalConfig.value.isVisible = false
        modalResult.value = result
        resolve(result)
      }

      modalConfig.value.onYes = () => handleResult(true)
    })
  }

  // Show auto-close message
  const showMessageAutoClose = (
    title: string = '', 
    msg: string = ''
  ): Promise<boolean> => {
    return new Promise((resolve) => {
      modalConfig.value = {
        title,
        message: msg,
        yesTitle: '',
        noTitle: '',
        template: '',
        isVisible: true
      }

      // Auto close after 3 seconds
      setTimeout(() => {
        modalConfig.value.isVisible = false
        modalResult.value = false
        resolve(false)
      }, 3000)
    })
  }

  // Close modal programmatically
  const closeModal = () => {
    modalConfig.value.isVisible = false
  }

  return {
    modalConfig,
    modalResult,
    showYesNoMessage,
    showOkMessage,
    showCustomMessage,
    showMessageAutoClose,
    closeModal
  }
}
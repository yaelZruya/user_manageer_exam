import { ref } from 'vue'

// Form validation utilities
export const useUtilities = () => {
  
  // Form validation function
  const isValidForm = (formData: Record<string, any>, rules: Record<string, any>) => {
    for (const field in rules) {
      if (!isFieldValid(formData[field], rules[field])) {
        return false
      }
    }
    return true
  }

  // Individual field validation
  const isFieldValid = (value: any, rule: any) => {
    if (rule.required && (!value || value.toString().trim() === '')) {
      return false
    }
    if (rule.email && !isValidEmail(value)) {
      return false
    }
    if (rule.minLength && value.toString().length < rule.minLength) {
      return false
    }
    return true
  }

  // Email validation
  const isValidEmail = (email: string) => {
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/
    return emailRegex.test(email)
  }

  // Multi-select configuration for Hebrew text
  const getMultiSelectTexts = () => {
    return {
      defaultTitle: 'בחר',
      checkAll: 'בחר הכל',
      uncheckAll: 'הסר הכל',
      allSelected: 'נבחר הכל',
      searchEmptyResult: 'אין תוצאות',
      checked: 'נבחר',
      checkedPlural: 'נבחרו',
      searchPlaceholder: 'חפש'
    }
  }

  const getMultiSelectSettings = () => {
    return {            
      showCheckAll: true,
      showUncheckAll: true,
      displayAllSelectedText: false,
      dynamicTitleMaxItems: 2
    }
  }

  const getMultiSelectWithSearchSettings = () => {
    return {
      enableSearch: true,
      showCheckAll: true,
      showUncheckAll: true,
      displayAllSelectedText: false,
      dynamicTitleMaxItems: 2
    }
  }

  return {
    isValidForm,
    isFieldValid,
    isValidEmail,
    getMultiSelectTexts,
    getMultiSelectSettings,
    getMultiSelectWithSearchSettings
  }
}
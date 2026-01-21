<script setup lang="ts">
import { onMounted, onUnmounted } from 'vue'
import { useLoader } from '../../composables/useLoader'

// Define props similar to Angular @Input
interface LoaderProps {
  loaderText?: string
  showManual?: boolean
}

const props = withDefaults(defineProps<LoaderProps>(), {
  loaderText: 'טוען נתונים...', // Default Hebrew text
  showManual: false
})

// Use the loader composable
const { isLoading } = useLoader()
</script>

<template>
  <div class="block-div" v-show="isLoading || showManual">
    <div class="ui active loader" style="text-align: center">
      <div style="font-size: 16px; color: #fff; margin-top: 34px; width: 100px">
        {{ loaderText }}
      </div>
    </div>
  </div>
</template>

<style scoped>
/* loader */
.block-div {
  position: fixed;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background-color: #000;
  opacity: 0.4;
  filter: Alpha(Opacity=40);
  z-index: 3000;
}

.ui.loader {
  display: none;
  position: absolute;
  top: 50%;
  left: 50%;
  margin: 0px;
  z-index: 1000;
  -webkit-transform: translateX(-50%) translateY(-50%);
  -moz-transform: translateX(-50%) translateY(-50%);
  -o-transform: translateX(-50%) translateY(-50%);
  -ms-transform: translateX(-50%) translateY(-50%);
  transform: translateX(-50%) translateY(-50%);
}

.ui.dimmer .loader {
  display: block;
}

.ui.loader.active,
.ui.loader.visible {
  display: block;
}

.ui.loader.disabled,
.ui.loader.hidden {
  display: none;
}

.ui.loader {
  width: 100px;
  height: 32px;
  background: url('/assets/images/loader-medium.gif') no-repeat;
  background-position: 48% 0px;
}
/* loader */
</style>
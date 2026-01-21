import { createRouter, createWebHistory } from 'vue-router'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/UserList',
      name: 'UserList',
      component: () => import('../views/UserListView.vue')
    },
    {
      path: '/UserUpdate/:id',
      name: 'UserUpdate', 
      component: () => import('../views/UserUpdateView.vue')
    },
    {
      path: '/',
      redirect: '/UserList'
    }
  ],
})

export default router

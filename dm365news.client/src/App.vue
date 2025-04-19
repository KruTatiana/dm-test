<script setup>
import { ref, computed } from 'vue'
import HeaderComponent from './components/HeaderComponent.vue'
import Home from './components/HomeComponent.vue'
// import NewsPage from './components/NewsPage.vue'
import FooterComponent from './components/FooterComponent.vue'

// const routes = {
//   '/': Home,
//   '/article': NewsPage
// }

// const currentPath = ref(window.location.hash)

// window.addEventListener('hashchange', () => {
//   currentPath.value = window.location.hash
// })

// const currentView = computed(() => {
//   return routes[currentPath.value.slice(1) || '/'] || NotFound
// })

</script>

<template>
  <header className="header">
    <HeaderComponent  />
  </header>
  <main className="main">
    <Home />
    <!-- <component :is="currentView" /> -->
  </main>
  <footer className="footer">
    <FooterComponent />
  </footer>
</template>

<style>
  .header {
    width: 100%;
    position: fixed;
    left: 0;
    top: 0;
    z-index: 100;
    background-color: #fff;
    box-shadow: 0 0 2px 0 rgba(0, 0, 0, 0.3);
  }

  .main {
    margin-top: 102px;
    min-height: 70vh;
  }

  .footer{
    width: 100%;
    min-height: 20vh;
    background-color: #4c4d50;
    color: #fff;
    padding-bottom: 2.5rem;
    padding-top: 2.625rem;
  }

</style>

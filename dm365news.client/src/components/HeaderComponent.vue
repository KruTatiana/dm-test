<script setup>
import { ref, computed } from 'vue';

  const containerClass = ref('container');
  const headerFlexClass = ref('header_flex');

</script>

<template>
  <div :class="[containerClass, headerFlexClass]">
      <img src="../assets/PNG/logo_b.png" alt="DM365" className="logo">
      <h1>News</h1>
  </div>

</template>

<style>

  h1{
    font-weight: 600;
    font-size: 2.5rem;
    margin: 0 auto;
  }

  .header_flex {
    display: flex;
    flex-direction: row;
    align-items: center;
    padding: 0.77rem 15px;
  }

  .logo {
    display: block;
    margin: 5px 0;
    max-width: 125px;
    width: 100%;
    object-fit: cover;
  }

  @media (max-width: 992px) {
    h1 {
      margin-left: 1rem;
      margin-right: auto;
    }
  }

  .logo {
    width: 30%;
  }


</style>

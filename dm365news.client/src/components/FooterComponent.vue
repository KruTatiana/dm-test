<script setup>
import { ref } from 'vue';

  const containerClass = ref('container');
  const footerGridClass = ref('footer_grid');
</script>

<template>
  <div :class="[containerClass, footerGridClass]">
    <img src="../assets/PNG/logo_w.png" alt="DM365" className="footer_logo">
    <div className="footer_center">
      <p><a href="tel:+1 855-365-1947" className="footer_tel">+1 855-365-1947</a></p>
      <p><a href="mailto:contact@datamanagement365.com" className="footer_email">contact@datamanagement365.com</a></p>
    </div>
    <div>
      <p>USA</p>
      <p>256 Bunn Drive, Suite 5,</p>
      <p>08540 Princeton, NJ</p>
    </div>
  </div>
</template>

<style>
  .footer_grid {
    display: grid;
    grid-template-columns: 1fr 1fr 1fr;
  }

  .footer_logo {
    grid-column: 1;
  }

  .footer_center {
    grid-column: 2;
  }

  .footer_tel {
    color: white;
    font-size: 2rem;
    text-decoration: none;
  }

  .footer_email {
    color: white;
    font-size: 1rem;
    text-decoration: none;
  }

  @media (max-width: 992px) {
    .footer_grid {
      display: flex;
      flex-direction: column;
    }

    .footer_logo {
      max-width:30%;
    }
  }

</style>

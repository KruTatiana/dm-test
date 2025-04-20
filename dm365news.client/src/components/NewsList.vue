<script setup>
  import { ref } from 'vue';

  defineProps(['date', 'type', 'title', 'text', 'img'])

  const containerBody = ref('body_container');

</script>

<template>
  <div :class="[containerBody]" >
    <div className="info_container">
      <p className="news_date">{{date}}</p>
      <p v-if="type" className="news_type">{{type}}</p>
    </div>
    <h2 className="news_header">{{title}}</h2>
    <p className="news_text">{{text}}</p>
  </div>
</template>

<style>

  .body_container {
    display: block;
    margin: 1.5rem 0 2.5rem;
    height: 350px;
    padding: 1.25rem 2rem;
    overflow: hidden;
    box-shadow: 0 0 0.0625rem 0 rgba(0, 0, 0, 0.6);
  }

  .news_date {
    width: 200px;
    margin-right: 5px;
    color: red;
  }

  .news_type {
    max-width: 60px;
    text-align: center;
    padding-left: 5px;
    padding-right: 5px;
    background-color: red;
    color: white;
  }

  .info_container {
    display: flex;
    flex-direction: row;
    margin-bottom: 0.5rem;
  }

  .news_header {
    margin-bottom: 0.5rem;
  }

  .news_text {
    max-height: 185px;
    margin-bottom: 2rem;
    overflow: hidden;
    font-size: 1.2rem;
    font-weight: lighter;
  }

</style>

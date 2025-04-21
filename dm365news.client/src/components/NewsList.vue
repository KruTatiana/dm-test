<script setup>
  import { computed } from 'vue';

  const { text, image, title, type, date } = defineProps(['date', 'type', 'title', 'text', 'image'])

  const baseUrl = 'https://localhost:7123';
  const imageUrl = computed(() => (image ? `${baseUrl}${image}` : null));
  const shortNews = computed(() => {
    const str = text.search(/[\.\!\;\?]/);
    return str != -1 ? text.slice(0, str + 1) : text;
  });

</script>

<template>
  <div className="body_container">
    <div className="image_container" v-if="imageUrl"><img :src="imageUrl" alt="Image"/></div>
    <div className="news_container">
      <div className="info_container">
        <p className="news_date">{{date}}</p>
        <p v-if="type" className="news_type">{{type}}</p>
      </div>
      <h2 className="news_header">{{title}}</h2>
      <p className="news_text">{{shortNews}}</p>
    </div>
  </div>
</template>

<style>

  .news_text::after {
    content: "[...]";
    color: lightgrey;
  }

  .body_container {
    display: grid;
    grid-template-columns: 1fr 4fr;
    margin: 1.5rem 0 2.5rem;
    height: 247px;
    padding: 0;
    overflow: hidden;
    box-shadow: 0 0 0.0625rem 0 rgba(0, 0, 0, 0.6);
  }

  .image_container {
    grid-column: 1;
    margin-right: 30px;
  }

  .news_container {
    grid-column: 2;
    margin-top: 1.2rem;
    margin-right: 3rem;
    margin-bottom: 0.5rem;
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

  @media (max-width: 992px){
    .body_container {
      display: flex;
      flex-direction: column;
      height: inherit;
    }
  }

</style>

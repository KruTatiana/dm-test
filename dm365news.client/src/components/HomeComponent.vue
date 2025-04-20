<script setup>
  import { ref, computed, onMounted, watch, toRaw } from 'vue';
  import NewsList from './NewsList.vue';

  const containerClass = ref('container');
  const containerMain = ref('main_container');

  let newsData = ref(null);
  const isLoading = ref(false);
  const error = ref(null);

  const query = ref('');

  const listArray = computed(() => Object.values(newsData.value || {}));

  //const queryNews = computed(() => {
  //  let listItem = List;
  //  let search = query.value;

  //  if(search){
  //    listItem = listItem.filter((i) => i.Title.indexOf(search) !== -1 || i.Text.indexOf(search) !== -1 || i.Type !==null && i.Type.indexOf(search) !== -1)
  //  }
  //  return listItem;
  //})

  const queryNews = computed(() => {
    const search = query.value.toLowerCase();
    return listArray.value.filter(
      (item) =>
        item.Title?.toLowerCase().includes(search) ||
        item.Text?.toLowerCase().includes(search) ||
        (item.Type && item.Type.toLowerCase().includes(search))
    );
  });

  onMounted(async () => {
    isLoading.value = true;
    error.value = null;
    try {
      const response = await fetch('/api/Mock');
      if (!response.ok) {
        throw new Error('Failed to fetch mock data');
      }
      const data = await response.json();
      newsData.value = data;
      console.log('Fetched data:', newsData.value);
      } catch (error) {
      console.error(error);
      error.value = error.message;
    }
    finally {
      isLoading.value = false;
  }
  });

  //const List = computed(() => newsData.value || []);

  //const listArray = computed(() => Object.values(newsData.value || {}));

  //const List = computed(() => {
  //  try {
  //    return newsData.value ? JSON.parse(JSON.stringify(newsData.value)) : [];
  //  } catch (e) {
  //    console.error("Error parsing List:", e);
  //    return [];
  //  }
  //});
  watch(newsData, (newValue) => {
    console.log('newsData updated:', newValue);
  });

  //watch(List, (newValue) => {
  //  console.log('List updated:', newValue);
  //});

  watch(listArray, (newValue) => {
    console.log('listArray updated:', listArray);
  });

</script>

<template>
  <div :class="[containerClass, containerMain]">
    <div className="search">
      <input type="search" placeholder="Search" v-model="query">
    </div>
    <NewsList v-if="queryNews && queryNews.length > 0" v-for="(item, index) in queryNews" :date="item.Date" :type="item.Type" :title="item.Title" :text="item.Text" :img="item.img" :key="index" />
    <p v-if="isLoading">Loading...</p>
    <p v-if="error">{{ error }}</p>
    <p v-if="queryNews && queryNews.length === 0 && !isLoading">No news found.</p>
  </div>
</template>

<style>

  .search {
    display: flex;
    justify-content: flex-end;
  }

  .search input {
    height: 2rem;
    padding-left: 8px;
  }

  .main_container {
    padding-top: 1.8rem;
  }

</style>

<script setup>
  import { ref, computed } from 'vue';
  import List from '../assets/list.json'
  import NewsList from './NewsList.vue';

  const containerClass = ref('container');
  const containerMain = ref('main_container');

  const query = ref('')

  const queryNews = computed(() => {
    let listItem = List;
    let search = query.value;

    if(search){
      listItem = listItem.filter((i) => i.Title.indexOf(search) !== -1 || i.Text.indexOf(search) !== -1 || i.Type !==null && i.Type.indexOf(search) !== -1)
    }
    return listItem;
  })

</script>

<template>
  <div :class="[containerClass, containerMain]">
    <div className="search">
      <input type="search" placeholder="Search" v-model="query">
    </div>
      <NewsList v-for="(item, index) in queryNews" :date="item.Date" :type="item.Type" :title="item.Title" :text="item.Text" :img="item.img" :key="index" />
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
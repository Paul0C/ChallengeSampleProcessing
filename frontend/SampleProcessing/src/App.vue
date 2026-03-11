<script setup lang="ts">
import { RouterView, RouterLink } from 'vue-router'
</script>

<template>
  <header class="app-header">
    <div class="container">
      <h1>Processamento de Amostras</h1>
      <nav>
        <RouterLink to="/">Upload</RouterLink>
      </nav>
    </div>
  </header>
  <RouterView />
</template>

<style scoped></style>

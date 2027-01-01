import { defineConfig } from 'vite';
import plugin from '@vitejs/plugin-react';
import tailwindcss from '@tailwindcss/vite';
import { fileURLToPath, URL } from "node:url";

// https://vitejs.dev/config/
export default defineConfig({
    plugins: [tailwindcss(),plugin()],
    resolve: {
        alias: {
            "@": fileURLToPath(new URL(".", import.meta.url))
        }
    },
    server: {
        port: 49957,
    }
})

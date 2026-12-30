FROM nginx:alpine

# Thay cấu hình mặc định của Nginx bằng cấu hình của mình
COPY nginx.conf /etc/nginx/conf.d/default.conf

# Copy giao diện web
COPY index.html style.css app.js /usr/share/nginx/html/

EXPOSE 80

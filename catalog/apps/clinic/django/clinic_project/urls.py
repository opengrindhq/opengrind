from django.urls import include, path

urlpatterns = [
    path("api/", include("clinic.urls")),
]

handler404 = "clinic.errors.not_found"
handler500 = "clinic.errors.server_error"

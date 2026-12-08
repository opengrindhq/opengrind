from django.urls import include, path

urlpatterns = [
    path("api/", include("depot.urls")),
]

handler404 = "depot.errors.not_found"
handler500 = "depot.errors.server_error"

from django.urls import path

from notes import views

urlpatterns = [
    path("api/notes", views.notes),
    path("api/notes/<int:note_id>/archive", views.archive),
]

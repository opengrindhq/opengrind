from django.db import models


class Role(models.TextChoices):
    PATIENT = "PATIENT"
    DOCTOR = "DOCTOR"
    ADMIN = "ADMIN"


class User(models.Model):
    """Anyone who signs in. Patients sign themselves up; the clinic creates doctors and admins."""

    email = models.CharField(max_length=120, unique=True)
    password_hash = models.CharField(max_length=128)
    full_name = models.CharField(max_length=120)
    role = models.CharField(max_length=16, choices=Role.choices)
    created_at = models.DateTimeField(help_text="UTC")

    class Meta:
        db_table = "app_user"

    def __str__(self):
        return self.email

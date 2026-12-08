from django.db import models


class Role(models.TextChoices):
    """CUSTOMER shops; PICKER works the warehouse floor; MANAGER runs the warehouse (stock, returns, reports); ADMIN
    manages accounts and can do everything a manager can."""

    CUSTOMER = "CUSTOMER"
    PICKER = "PICKER"
    MANAGER = "MANAGER"
    ADMIN = "ADMIN"


class User(models.Model):
    """An account: a customer or a member of staff. Emails are stored in lower case."""

    email = models.CharField(max_length=120, unique=True)
    password_hash = models.CharField(max_length=128)
    full_name = models.CharField(max_length=100)
    role = models.CharField(max_length=16, choices=Role.choices)
    created_at = models.DateTimeField(help_text="UTC")

    class Meta:
        db_table = "users"

    def __str__(self):
        return self.email

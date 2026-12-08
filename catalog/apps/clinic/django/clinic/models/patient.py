from django.db import models

from clinic.models.user import User


class Patient(models.Model):
    user = models.OneToOneField(User, on_delete=models.PROTECT, related_name="patient")
    date_of_birth = models.DateField(null=True, blank=True)
    phone = models.CharField(max_length=32, null=True, blank=True)
    # The insurer's name, or None for a patient who pays everything.
    insurer = models.CharField(max_length=80, null=True, blank=True)
    # The share of each invoice, after any discount, that the insurer pays: 0 to 100.
    insurance_cover_percent = models.PositiveSmallIntegerField(default=0)

    @property
    def full_name(self) -> str:
        return self.user.full_name

    def set_insurance(self, insurer: str | None, cover_percent: int):
        self.insurer = insurer
        self.insurance_cover_percent = 0 if insurer is None else cover_percent

    def __str__(self):
        return self.full_name

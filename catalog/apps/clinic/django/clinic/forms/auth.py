from django import forms
from django.core.exceptions import ValidationError

from clinic.forms.fields import DateField, TextField
from clinic.util.clinic_time import clinic_time


class RegisterForm(forms.Form):
    """Self sign-up; it always makes a patient. Doctors and admins are created by the clinic."""

    email = TextField(blank_ok=False, max_length=120, email=True)
    password = TextField(blank_ok=False, min_length=8, max_length=72)
    fullName = TextField(blank_ok=False, max_length=120)
    dateOfBirth = DateField(required=False)
    phone = TextField(pattern=r"[0-9 +()-]{6,32}", pattern_message="must be a phone number")

    def clean_dateOfBirth(self):
        born = self.cleaned_data["dateOfBirth"]
        if born is not None and born >= clinic_time().today():
            raise ValidationError("must be a past date")
        return born


class LoginForm(forms.Form):
    email = TextField(blank_ok=False)
    password = TextField(blank_ok=False)

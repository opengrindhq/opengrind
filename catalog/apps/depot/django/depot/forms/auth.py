from django import forms

from depot.forms.fields import ChoiceField, TextField
from depot.models import Role


class RegisterForm(forms.Form):
    """A customer signing up. Staff accounts are made by an admin (StaffForm)."""

    email = TextField(not_blank=True, max_length=120, email=True)
    password = TextField(not_blank=True, min_length=8, max_length=72)
    fullName = TextField(not_blank=True, max_length=100)


class LoginForm(forms.Form):
    email = TextField(not_blank=True)
    password = TextField(not_blank=True)


class StaffForm(RegisterForm):
    """An admin making a staff account."""

    role = ChoiceField(Role.values)

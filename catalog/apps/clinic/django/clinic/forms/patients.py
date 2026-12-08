from django import forms

from clinic.forms.fields import TextField, WholeNumberField


class InsuranceForm(forms.Form):
    """Sets or clears a patient's insurance: a missing or empty insurer means none."""

    insurer = TextField(max_length=80)
    coverPercent = WholeNumberField(default=0, min_value=0, max_value=100)

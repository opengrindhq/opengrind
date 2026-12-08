from django import forms

from clinic.forms.fields import FlagField, LocalDateTimeField, TextField, WholeNumberField


class BookingForm(forms.Form):
    """`patientId` is for the front desk booking on a patient's behalf; a patient books for themselves and leaves it
    out."""

    doctorId = WholeNumberField()
    startsAt = LocalDateTimeField()
    reason = TextField(max_length=200)
    patientId = WholeNumberField(required=False)


class RescheduleForm(forms.Form):
    startsAt = LocalDateTimeField()


class CompleteForm(forms.Form):
    """The optional body of the complete call."""

    note = TextField(max_length=500)


class NoShowForm(forms.Form):
    """The optional body of the no-show call; without one, nothing is noted and no fee is charged."""

    note = TextField(max_length=500)
    chargeFee = FlagField(required=False)

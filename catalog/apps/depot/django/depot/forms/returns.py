from django import forms

from depot.forms.fields import FlagField, ListField, TextField, WholeNumberField


class ReturnLineForm(forms.Form):
    """`lineId` is the order line's id."""

    lineId = WholeNumberField(long=True)
    quantity = WholeNumberField(min_value=1)


class NewReturnForm(forms.Form):
    orderId = WholeNumberField(long=True)
    reason = TextField(not_blank=True, max_length=200)
    lines = ListField(ReturnLineForm, not_empty=True, max_items=20)


class InspectionForm(forms.Form):
    lineId = WholeNumberField(long=True)
    resellable = FlagField()


class ReceiveForm(forms.Form):
    """What the warehouse found in the parcel. A line left out is taken as resellable."""

    lines = ListField(InspectionForm, max_items=20)


class RejectForm(forms.Form):
    note = TextField(not_blank=True, max_length=200)

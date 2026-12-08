from decimal import Decimal

from django import forms

from clinic.forms.fields import AmountField, ListField, TextField, WholeNumberField


class LineForm(forms.Form):
    description = TextField(blank_ok=False, max_length=120)
    quantity = WholeNumberField(default=0, min_value=1, max_value=100)
    unitPrice = AmountField(min_value=Decimal("0.00"))


class CreateInvoiceForm(forms.Form):
    """A draft invoice for a completed visit: 1 to 20 lines, each a LineForm, and a discount of 0 to 50 percent."""

    appointmentId = WholeNumberField()
    lines = ListField(min_items=1, max_items=20, item_form=LineForm)
    discountPercent = WholeNumberField(default=0, min_value=0, max_value=50)

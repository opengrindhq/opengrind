from django import forms

from depot.forms.fields import ListField, ObjectField, TextField, WholeNumberField


class LineForm(forms.Form):
    """One line of a checkout: a product and a whole number of units, 1 to 99."""

    productId = WholeNumberField(long=True)
    quantity = WholeNumberField(min_value=1, max_value=99)


class ShipToForm(forms.Form):
    name = TextField(not_blank=True, max_length=100)
    line1 = TextField(not_blank=True, max_length=120)
    city = TextField(not_blank=True, max_length=80)
    postalCode = TextField(not_blank=True, max_length=16)


class CheckoutForm(forms.Form):
    """An order: 1 to 20 lines, each a LineForm, and the address it ships to."""

    lines = ListField(LineForm, not_empty=True, max_items=20)
    shipTo = ObjectField(ShipToForm)


class PayForm(forms.Form):
    paymentReference = TextField(not_blank=True, max_length=64)


class ShipForm(forms.Form):
    carrier = TextField(not_blank=True, max_length=40)
    trackingCode = TextField(not_blank=True, max_length=64)

from django import forms

from depot.forms.fields import FlagField, TextField, WholeNumberField

SKU = r"[A-Z]{3}-[A-Z]{3}-[0-9]{2}"


class NewProductForm(forms.Form):
    sku = TextField(not_blank=True, pattern=SKU, pattern_message="must look like KIT-MUG-01")
    name = TextField(not_blank=True, max_length=120)
    categoryId = WholeNumberField(long=True)
    priceCents = WholeNumberField(min_value=0, max_value=10_000_000)


class ProductUpdateForm(forms.Form):
    name = TextField(not_blank=True, max_length=120)
    categoryId = WholeNumberField(long=True)
    priceCents = WholeNumberField(min_value=0, max_value=10_000_000)
    active = FlagField()


class AdjustmentForm(forms.Form):
    """A count correction: goods found, broken or lost. `delta` is added to what is on hand."""

    productId = WholeNumberField(long=True)
    locationId = WholeNumberField(long=True)
    delta = WholeNumberField(min_value=-10_000, max_value=10_000)
    reason = TextField(not_blank=True, max_length=200)

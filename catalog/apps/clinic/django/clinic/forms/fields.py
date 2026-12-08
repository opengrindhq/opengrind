"""Form fields for JSON bodies, with the API's own wording for what is wrong."""
import re
from datetime import datetime

from django import forms
from django.core.exceptions import ValidationError
from django.core.validators import validate_email

# The code of an error that comes from inside a list's item, whose message already starts with the item's place.
NESTED = "nested"

MESSAGES = {
    "required": "must not be null",
    "invalid": "cannot read this value",
    "min_value": "must be greater than or equal to %(limit_value)s",
    "max_value": "must be less than or equal to %(limit_value)s",
    "max_digits": "numeric value out of bounds (<8 digits>.<2 digits> expected)",
    "max_decimal_places": "numeric value out of bounds (<8 digits>.<2 digits> expected)",
    "max_whole_digits": "numeric value out of bounds (<8 digits>.<2 digits> expected)",
}


def messages(**extra) -> dict:
    return {**MESSAGES, **extra}


class TextField(forms.Field):
    """Text as sent; the services trim it. `blank_ok=False` refuses missing text and text that is only spaces."""

    def __init__(self, *, blank_ok=True, min_length=0, max_length=None, pattern=None, pattern_message=None,
                 email=False):
        super().__init__(required=False)
        self.blank_ok, self.min_size, self.max_size = blank_ok, min_length, max_length
        self.pattern, self.pattern_message, self.email = pattern, pattern_message, email

    def clean(self, value):
        if value is None or isinstance(value, str) and not value.strip():
            if not self.blank_ok:
                raise ValidationError("must not be blank", code="blank")
            if value is None:
                return None
        if not isinstance(value, str):
            raise ValidationError(MESSAGES["invalid"], code="invalid")
        if self.max_size is not None and not self.min_size <= len(value) <= self.max_size:
            raise ValidationError(f"size must be between {self.min_size} and {self.max_size}", code="size")
        if self.email and value.strip():
            try:
                validate_email(value)
            except ValidationError:
                raise ValidationError("must be a well-formed email address", code="email")
        if self.pattern is not None and value and not re.fullmatch(self.pattern, value):
            raise ValidationError(self.pattern_message, code="pattern")
        return value


class WholeNumberField(forms.IntegerField):
    """A whole number. With `default`, a missing value is that number."""

    def __init__(self, *, default=None, **kwargs):
        self.default = default
        super().__init__(required=default is None and kwargs.pop("required", True),
                         error_messages=messages(**kwargs.pop("error_messages", {})), **kwargs)

    def to_python(self, value):
        if isinstance(value, bool) or isinstance(value, float) and not value.is_integer():
            raise ValidationError(self.error_messages["invalid"], code="invalid")
        value = super().to_python(value)
        return self.default if value is None else value


class AmountField(forms.DecimalField):
    """An amount of money: a JSON number or a string, at most two decimals."""

    def __init__(self, **kwargs):
        super().__init__(max_digits=10, decimal_places=2, error_messages=messages(), **kwargs)

    def to_python(self, value):
        if isinstance(value, bool):
            raise ValidationError(self.error_messages["invalid"], code="invalid")
        return super().to_python(value)


class LocalDateTimeField(forms.DateTimeField):
    """A local date and time with no zone, such as `2027-03-16T10:30:00`."""

    def __init__(self, **kwargs):
        super().__init__(error_messages=messages(), **kwargs)

    def to_python(self, value):
        if value in self.empty_values:
            return None
        if not isinstance(value, str):
            raise ValidationError(self.error_messages["invalid"], code="invalid")
        try:
            parsed = datetime.fromisoformat(value)
        except ValueError:
            raise ValidationError(self.error_messages["invalid"], code="invalid")
        if parsed.tzinfo is not None:
            raise ValidationError(self.error_messages["invalid"], code="invalid")
        return parsed


class DateField(forms.DateField):
    def __init__(self, **kwargs):
        super().__init__(input_formats=["%Y-%m-%d"], error_messages=messages(), **kwargs)


class ClockTimeField(forms.TimeField):
    """A time of day, `09:00`."""

    def __init__(self, **kwargs):
        super().__init__(input_formats=["%H:%M", "%H:%M:%S"], error_messages=messages(), **kwargs)


class FlagField(forms.Field):
    """true or false; missing means false."""

    def to_python(self, value):
        if value in (None, ""):
            return False
        if not isinstance(value, bool):
            raise ValidationError(MESSAGES["invalid"], code="invalid")
        return value


class ListField(forms.Field):
    """A JSON list of `min_items` to `max_items` items. With `item_form`, each item is checked by that form and
    becomes its cleaned data; without one, the items are kept as they came."""

    def __init__(self, *, min_items=0, max_items=None, item_form=None, **kwargs):
        self.min_items, self.max_items, self.item_form = min_items, max_items, item_form
        super().__init__(error_messages=messages(), **kwargs)

    def to_python(self, value):
        if value is None:
            return None
        if not isinstance(value, list):
            raise ValidationError(MESSAGES["invalid"], code="invalid")
        return value

    def validate(self, value):
        if value is None:
            if self.required:
                raise ValidationError(MESSAGES["required"], code="required")
            return
        if self.min_items and not value:
            raise ValidationError("must not be empty", code="empty")
        if self.max_items is not None and len(value) > self.max_items:
            raise ValidationError(f"size must be between {self.min_items} and {self.max_items}", code="size")

    def clean(self, value):
        value = super().clean(value)
        if value is None or self.item_form is None:
            return value
        cleaned = []
        for index, item in enumerate(value):
            if not isinstance(item, dict):
                raise ValidationError(f"[{index}]: {MESSAGES['invalid']}", code=NESTED)
            form = self.item_form(data=item)
            if not form.is_valid():
                field, errors = next(iter(form.errors.as_data().items()))
                raise ValidationError(f"[{index}].{field}: {errors[0].messages[0]}", code=NESTED)
            cleaned.append(form.cleaned_data)
        return cleaned

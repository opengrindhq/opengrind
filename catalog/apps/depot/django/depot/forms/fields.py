"""Form fields for JSON bodies, with the API's own wording for what is wrong.

A value of the wrong kind (an object where a number belongs, a word where a number belongs) can't be read at all:
the whole request is a 400 that says so, before any field is checked. A value that reads but breaks a rule is a 400
that names the field.
"""
import re

from django import forms
from django.core.exceptions import ValidationError

from depot.errors import ApiError

BAD_BODY = "the request body is missing or is not valid JSON"

# The code of an error that comes from inside a list or an object, whose message already starts with the place.
NESTED = "nested"

INT_RANGE = (-2**31, 2**31 - 1)
LONG_RANGE = (-2**63, 2**63 - 1)

# An email as the API accepts it: a local part and a domain of dot-separated labels.
_ATOM = r"[a-z0-9!#$%&'*+/=?^_`{|}~\u0080-￿-]+"
_LABEL = r"[a-z0-9\u0080-￿]([a-z0-9\u0080-￿-]*[a-z0-9\u0080-￿])?"
EMAIL = re.compile(rf"{_ATOM}(\.{_ATOM})*@{_LABEL}(\.{_LABEL})*", re.IGNORECASE)


def unreadable():
    return ApiError.bad_request(BAD_BODY)


class TextField(forms.Field):
    """Text as sent; the services trim it. A number or a flag is read as its text."""

    def __init__(self, *, not_blank=False, min_length=0, max_length=None, pattern=None, pattern_message=None,
                 email=False):
        super().__init__(required=False)
        self.not_blank, self.min_size, self.max_size = not_blank, min_length, max_length
        self.pattern, self.pattern_message, self.email = pattern, pattern_message, email

    def to_python(self, value):
        if value is None or isinstance(value, str):
            return value
        if isinstance(value, bool):
            return "true" if value else "false"
        if isinstance(value, (int, float)):
            return str(value)
        raise unreadable()

    def validate(self, value):
        if self.not_blank and (value is None or not value.strip()):
            raise ValidationError("must not be blank", code="blank")
        if value is None:
            return
        if self.max_size is not None and not self.min_size <= len(value) <= self.max_size:
            raise ValidationError(f"size must be between {self.min_size} and {self.max_size}", code="size")
        if self.pattern is not None and not re.fullmatch(self.pattern, value):
            raise ValidationError(self.pattern_message, code="pattern")
        if self.email and value and not EMAIL.fullmatch(value):
            raise ValidationError("must be a well-formed email address", code="email")


class WholeNumberField(forms.Field):
    """A whole number. `long=True` takes ids, which may be larger than an int. A number with a fraction loses it, and
    text that is a number is read as one."""

    def __init__(self, *, required=True, min_value=None, max_value=None, long=False):
        super().__init__(required=False)
        self.must_have, self.min_value, self.max_value = required, min_value, max_value
        self.range = LONG_RANGE if long else INT_RANGE

    def to_python(self, value):
        if value is None:
            return None
        if isinstance(value, bool):
            raise unreadable()
        if isinstance(value, str):
            text = value.strip()
            if not text:
                return None
            if not re.fullmatch(r"[+-]?[0-9]+", text):
                raise unreadable()
            value = int(text)
        elif isinstance(value, float):
            if value != value or value in (float("inf"), float("-inf")):
                raise unreadable()
            value = int(value)
        elif not isinstance(value, int):
            raise unreadable()
        if not self.range[0] <= value <= self.range[1]:
            raise unreadable()
        return value

    def validate(self, value):
        if value is None:
            if self.must_have:
                raise ValidationError("must not be null", code="required")
            return
        if self.min_value is not None and value < self.min_value:
            raise ValidationError(f"must be greater than or equal to {self.min_value}", code="min_value")
        if self.max_value is not None and value > self.max_value:
            raise ValidationError(f"must be less than or equal to {self.max_value}", code="max_value")


class FlagField(forms.Field):
    """true or false (also as text, or as 0 and 1)."""

    def __init__(self, *, required=True):
        super().__init__(required=False)
        self.must_have = required

    def to_python(self, value):
        if value is None or isinstance(value, bool):
            return value
        if isinstance(value, str) and value.strip().lower() in ("true", "false"):
            return value.strip().lower() == "true"
        if isinstance(value, int):
            return value != 0
        raise unreadable()

    def validate(self, value):
        if value is None and self.must_have:
            raise ValidationError("must not be null", code="required")


class ChoiceField(forms.Field):
    """One of a fixed set of names, such as a role; any other text can't be read."""

    def __init__(self, choices, *, required=True):
        super().__init__(required=False)
        self.names, self.must_have = tuple(choices), required

    def to_python(self, value):
        if value is None:
            return None
        if not isinstance(value, str) or value not in self.names:
            raise unreadable()
        return value

    def validate(self, value):
        if value is None and self.must_have:
            raise ValidationError("must not be null", code="required")


def _first_error(form) -> tuple[str, str, str]:
    name, errors = next(iter(form.errors.as_data().items()))
    error = errors[0]
    return name, error.messages[0], error.code


def _place(name: str, message: str, code: str) -> str:
    """How an error inside an object or a list item reads: `.city: must not be blank`, `[0].quantity: ...`."""
    return f"{name}{message}" if code == NESTED else f".{name}: {message}"


class ObjectField(forms.Field):
    """A JSON object checked by its own form, such as the address an order ships to."""

    def __init__(self, form_class, *, required=True):
        super().__init__(required=False)
        self.form_class, self.must_have = form_class, required

    def to_python(self, value):
        if value is not None and not isinstance(value, dict):
            raise unreadable()
        return value

    def validate(self, value):
        if value is None and self.must_have:
            raise ValidationError("must not be null", code="required")

    def clean(self, value):
        value = super().clean(value)
        if value is None:
            return None
        form = self.form_class(data=value)
        if not form.is_valid():
            raise ValidationError(_place(*_first_error(form)), code=NESTED)
        return form.cleaned_data


class ListField(forms.Field):
    """A JSON list of at most `max_items` objects, each checked by `item_form`. `not_empty` refuses a missing or
    empty list."""

    def __init__(self, item_form, *, not_empty=False, max_items=None):
        super().__init__(required=False)
        self.item_form, self.not_empty, self.max_items = item_form, not_empty, max_items

    def to_python(self, value):
        if value is None:
            return None
        if not isinstance(value, list) or any(item is not None and not isinstance(item, dict) for item in value):
            raise unreadable()
        return value

    def validate(self, value):
        if self.not_empty and not value:
            raise ValidationError("must not be empty", code="empty")
        if value is not None and self.max_items is not None and len(value) > self.max_items:
            raise ValidationError(f"size must be between 0 and {self.max_items}", code="size")

    def clean(self, value):
        value = self.to_python(value)
        # Every item is read before anything is checked, so that one that can't be read wins.
        item_forms = [None if item is None else self.item_form(data=item) for item in value or []]
        for form in item_forms:
            if form is not None:
                form.is_valid()
        self.validate(value)
        if value is None:
            return None
        for index, form in enumerate(item_forms):
            if form is None:
                raise ValidationError(f"[{index}]: must not be null", code=NESTED)
            if not form.is_valid():
                raise ValidationError(f"[{index}]" + _place(*_first_error(form)), code=NESTED)
        return [form.cleaned_data for form in item_forms]

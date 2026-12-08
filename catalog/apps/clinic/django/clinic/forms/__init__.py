"""Request bodies, checked with Django forms fed from JSON. A failed check is a 400 that names the first field that
failed, such as `lines[0].quantity: must be greater than or equal to 1`."""
from clinic.errors import ApiError
from clinic.forms.fields import NESTED


def validate(form_class, data: dict) -> dict:
    """The form's cleaned data, or a 400 for the first field that failed."""
    form = form_class(data=data)
    if not form.is_valid():
        raise ApiError.bad_request(first_error(form))
    return form.cleaned_data


def first_error(form) -> str:
    for name, errors in form.errors.as_data().items():
        for error in errors:
            message = error.messages[0]
            if name == "__all__":
                return message
            return f"{name}{message}" if error.code == NESTED else f"{name}: {message}"
    return "invalid request"

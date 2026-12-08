import functools
import json
import re
from datetime import date

from django.http import JsonResponse

from depot.errors import ApiError, error_response
from depot.forms.fields import BAD_BODY, INT_RANGE, LONG_RANGE

WHOLE = re.compile(r"[+-]?[0-9]+")


def allow(*methods):
    """Lets a view answer only these methods; any other gets a 405 in the API's error shape. A record id in the path
    (`order_id`, ...) arrives as a number; one that isn't is a 400."""

    def decorate(view):
        @functools.wraps(view)
        def wrapper(request, *args, **kwargs):
            if request.method not in methods:
                response = error_response(405, f"method {request.method} is not allowed here")
                response["Allow"] = ", ".join(methods)
                return response
            kwargs = {name: _path_id(value) for name, value in kwargs.items()}
            return view(request, *args, **kwargs)

        return wrapper

    return decorate


def by_method(**views):
    """One path answered by a different view for each method, such as GET and POST on /api/orders."""

    def dispatch(request, *args, **kwargs):
        view = views.get(request.method.lower())
        if view is None:
            response = error_response(405, f"method {request.method} is not allowed here")
            response["Allow"] = ", ".join(name.upper() for name in views)
            return response
        return view(request, *args, **kwargs)

    return dispatch


def _path_id(raw: str) -> int:
    value = _whole(raw, LONG_RANGE)
    if value is None:
        raise ApiError.bad_request(f"id: cannot read '{raw}'")
    return value


def _whole(raw: str, bounds: tuple) -> int | None:
    text = raw.strip()
    if not WHOLE.fullmatch(text):
        return None
    value = int(text)
    return value if bounds[0] <= value <= bounds[1] else None


def read_json(request, *, optional=False) -> dict | None:
    """The JSON object in the request body. With `optional`, an empty body (or `null`) reads as None."""
    if not request.body.strip():
        if optional:
            return None
        raise ApiError.bad_request(BAD_BODY)
    if request.content_type != "application/json":
        raise ApiError(415, f"content type '{request.content_type}' is not supported; send application/json")
    try:
        data = json.loads(request.body)
    except (ValueError, UnicodeDecodeError):
        raise ApiError.bad_request(BAD_BODY)
    if data is None and optional:
        return None
    if not isinstance(data, dict):
        raise ApiError.bad_request(BAD_BODY)
    return data


def _raw(request, name: str) -> str | None:
    """A query parameter, or None when it is missing or empty."""
    raw = request.GET.get(name)
    return None if raw is None or not raw.strip() else raw


def query_int(request, name: str, *, default: int) -> int:
    raw = _raw(request, name)
    if raw is None:
        return default
    value = _whole(raw, INT_RANGE)
    if value is None:
        raise ApiError.bad_request(f"{name}: cannot read '{raw}'")
    return value


def query_id(request, name: str) -> int | None:
    raw = _raw(request, name)
    if raw is None:
        return None
    value = _whole(raw, LONG_RANGE)
    if value is None:
        raise ApiError.bad_request(f"{name}: cannot read '{raw}'")
    return value


def query_choice(request, name: str, choices) -> str | None:
    """One of a fixed set of names, such as a status; missing or empty means none."""
    raw = _raw(request, name)
    if raw is None:
        return None
    if raw.strip() not in choices:
        raise ApiError.bad_request(f"{name}: cannot read '{raw}'")
    return raw.strip()


def query_date(request, name: str) -> date:
    raw = _raw(request, name)
    if raw is None:
        raise ApiError.bad_request(f"{name}: is required")
    try:
        return date.fromisoformat(raw)
    except ValueError:
        raise ApiError.bad_request(f"{name}: cannot read '{raw}'")


def json_response(data, status: int = 200) -> JsonResponse:
    return JsonResponse(data, status=status, safe=False)

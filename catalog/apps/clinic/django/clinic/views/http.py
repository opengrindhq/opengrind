import functools
import json
from datetime import date

from django.http import JsonResponse

from clinic.errors import ApiError, error_response

BAD_BODY = "the request body is missing or is not valid JSON"


def allow(*methods):
    """Lets a view answer only these methods; any other gets a 405 in the API's error shape."""

    def decorate(view):
        @functools.wraps(view)
        def wrapper(request, *args, **kwargs):
            if request.method not in methods:
                response = error_response(405, f"method {request.method} is not allowed here")
                response["Allow"] = ", ".join(methods)
                return response
            return view(request, *args, **kwargs)

        return wrapper

    return decorate


def read_json(request, *, optional=False) -> dict:
    """The JSON object in the request body. With `optional`, an empty body reads as `{}`."""
    if not request.body.strip():
        if optional:
            return {}
        raise ApiError.bad_request(BAD_BODY)
    if request.content_type != "application/json":
        raise ApiError(415, f"content type '{request.content_type}' is not supported; send application/json")
    try:
        data = json.loads(request.body)
    except (ValueError, UnicodeDecodeError):
        raise ApiError.bad_request(BAD_BODY)
    if not isinstance(data, dict):
        raise ApiError.bad_request(BAD_BODY)
    return data


def query_int(request, name: str, *, default: int, minimum: int | None = None, maximum: int | None = None) -> int:
    raw = request.GET.get(name)
    if raw is None or raw == "":
        return default
    try:
        value = int(raw)
    except ValueError:
        raise ApiError.bad_request(f"{name}: cannot read '{raw}'")
    if minimum is not None and value < minimum:
        raise ApiError.bad_request(f"{name}: must be greater than or equal to {minimum}")
    if maximum is not None and value > maximum:
        raise ApiError.bad_request(f"{name}: must be less than or equal to {maximum}")
    return value


def query_date(request, name: str) -> date:
    raw = request.GET.get(name)
    if raw is None:
        raise ApiError.bad_request(f"{name}: is required")
    try:
        return date.fromisoformat(raw)
    except ValueError:
        raise ApiError.bad_request(f"{name}: cannot read '{raw}'")


def json_response(data, status: int = 200) -> JsonResponse:
    return JsonResponse(data, status=status, safe=False)

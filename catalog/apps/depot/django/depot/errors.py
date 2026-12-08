"""Every error the API returns is JSON, `{"error": "..."}`, with a fitting status."""
import logging

from django.db import IntegrityError
from django.http import JsonResponse

log = logging.getLogger(__name__)


class ApiError(Exception):
    """An error the API reports on purpose. Its message is shown to the caller, so it never holds anything
    private."""

    def __init__(self, status: int, message: str):
        super().__init__(message)
        self.status = status
        self.message = message

    @classmethod
    def bad_request(cls, message):
        return cls(400, message)

    @classmethod
    def unauthorized(cls, message):
        return cls(401, message)

    @classmethod
    def forbidden(cls, message):
        return cls(403, message)

    @classmethod
    def not_found(cls, what, record_id):
        return cls(404, f"{what} {record_id} not found")

    @classmethod
    def conflict(cls, message):
        return cls(409, message)


def error_response(status: int, message: str) -> JsonResponse:
    return JsonResponse({"error": message}, status=status)


class ApiErrorMiddleware:
    """Turns what a view raises into the JSON error body."""

    def __init__(self, get_response):
        self.get_response = get_response

    def __call__(self, request):
        return self.get_response(request)

    def process_exception(self, request, exception):
        if isinstance(exception, ApiError):
            return error_response(exception.status, exception.message)
        if isinstance(exception, IntegrityError):
            log.warning("constraint violated", exc_info=exception)
            return error_response(409, "the change conflicts with existing data")
        log.error("unexpected error", exc_info=exception)
        return error_response(500, "internal error")


def not_found(request, exception=None):
    return error_response(404, "no such endpoint")


def server_error(request):
    return error_response(500, "internal error")

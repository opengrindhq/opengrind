from clinic.errors import error_response
from clinic.security.access import ANYONE, SIGNED_IN, rule_for
from clinic.security.tokens import token_service

PREFIX = "Bearer "


class TokenAuthenticationMiddleware:
    """Reads `Authorization: Bearer <token>` and, when the token is good, sets `request.principal`. A missing or bad
    token leaves the request anonymous (`None`); the access rules decide whether that is allowed."""

    def __init__(self, get_response):
        self.get_response = get_response

    def __call__(self, request):
        header = request.headers.get("Authorization", "")
        request.principal = None
        if header.startswith(PREFIX):
            request.principal = token_service().verify(header[len(PREFIX):].strip())
        return self.get_response(request)


class AccessRulesMiddleware:
    """Applies clinic.security.access.RULES: 401 without a good token where one is needed, 403 for the wrong role."""

    def __init__(self, get_response):
        self.get_response = get_response

    def __call__(self, request):
        rule = rule_for(request.method, request.path_info)
        allow = SIGNED_IN if rule is None else rule.allow
        if allow != ANYONE:
            if request.principal is None:
                return error_response(401, "authentication required")
            if allow != SIGNED_IN and request.principal.role not in allow:
                return error_response(403, "forbidden")
        return self.get_response(request)

"""Who may call what. These are the coarse rules, by method and path, checked before any view runs; the services
check ownership (a customer's own order or return).

The first rule that matches a request decides. In a path pattern, `*` stands for one segment and `**` for any
number of them, none included.
"""
from dataclasses import dataclass

from depot.models import Role

ANY_METHOD = ()
ANYONE = "anyone"
SIGNED_IN = "signed in"

WAREHOUSE = (Role.PICKER, Role.MANAGER, Role.ADMIN)
MANAGERS = (Role.MANAGER, Role.ADMIN)


@dataclass(frozen=True)
class Rule:
    methods: tuple
    paths: tuple
    allow: object  # ANYONE, SIGNED_IN, or a tuple of roles

    def matches(self, method: str, path: str) -> bool:
        if self.methods and method not in self.methods:
            return False
        return any(path_matches(pattern, path) for pattern in self.paths)


RULES = [
    Rule(("POST",), ("/api/auth/register", "/api/auth/login"), ANYONE),
    Rule(("GET",), ("/api/categories", "/api/products", "/api/products/*"), ANYONE),
    Rule(ANY_METHOD, ("/api/admin/**",), (Role.ADMIN,)),
    Rule(ANY_METHOD, ("/api/reports/**",), MANAGERS),
    Rule(("POST",), ("/api/products",), MANAGERS),
    Rule(("PUT",), ("/api/products/*",), MANAGERS),
    Rule(("POST",), ("/api/stock/**",), MANAGERS),
    Rule(ANY_METHOD, ("/api/stock/**", "/api/locations", "/api/picking/**"), WAREHOUSE),
    Rule(("GET",), ("/api/orders",), WAREHOUSE),
    Rule(("POST",), ("/api/orders",), (Role.CUSTOMER,)),
    Rule(("POST",), ("/api/orders/*/pick", "/api/orders/*/ship"), WAREHOUSE),
    Rule(("POST",), ("/api/returns",), (Role.CUSTOMER,)),
    Rule(("GET",), ("/api/returns",), MANAGERS),
    Rule(("POST",), ("/api/returns/**",), MANAGERS),
    Rule(ANY_METHOD, ("/**",), SIGNED_IN),
]


def rule_for(method: str, path: str) -> Rule | None:
    return next((rule for rule in RULES if rule.matches(method, path)), None)


def path_matches(pattern: str, path: str) -> bool:
    return _segments_match(pattern.strip("/").split("/"), [s for s in path.strip("/").split("/") if s])


def _segments_match(pattern: list, segments: list) -> bool:
    if not pattern:
        return not segments
    head, rest = pattern[0], pattern[1:]
    if head == "**":
        return any(_segments_match(rest, segments[i:]) for i in range(len(segments) + 1))
    if not segments:
        return False
    if head != "*" and head != segments[0]:
        return False
    return _segments_match(rest, segments[1:])

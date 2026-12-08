from dataclasses import dataclass, field


@dataclass(frozen=True)
class Permission:
    resource: str
    action: str

    def matches(self, resource, action):
        return self.resource in ("*", resource) and self.action in ("*", action)


@dataclass
class Role:
    name: str
    grants: set = field(default_factory=set)
    parents: set = field(default_factory=set)


@dataclass
class Request:
    user: str
    resource: str
    action: str
    at: int
    owner: str

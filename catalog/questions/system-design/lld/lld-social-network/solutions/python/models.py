from dataclasses import dataclass, field


@dataclass(eq=False)
class User:
    """One member, with who they follow, who they blocked and their own posts."""

    name: str
    audience: object  # the audience that new posts get
    following: set = field(default_factory=set)
    blocked: set = field(default_factory=set)
    posts: list = field(default_factory=list)


@dataclass(eq=False)
class Post:
    """One post: who wrote it, what kind it is and who may see it."""

    id: str
    number: int
    author: User
    kind: object
    content: str
    audience: object
    at: int

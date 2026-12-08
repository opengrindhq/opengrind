"""What a release requires: a package name and the range of its versions that will do."""
import re

from .ranges import ANY, parse_range

NAME = re.compile(r"[a-z0-9][a-z0-9-]*")


class BadRequirement(ValueError):
    """A requirement that can't be read."""


class Requirement:
    def __init__(self, name, wanted):
        self.name = name        # a package name, such as "log"
        self.wanted = wanted    # the Range of its versions that will do

    def __str__(self):
        return f"{self.name} {self.wanted}"

    def __repr__(self):
        return f"Requirement({self})"


def parse_requirement(text):
    """One requirement, such as "log ^1.4" or "log" for any version."""
    text = text.strip()
    name, _, rest = text.partition(" ")
    if not NAME.fullmatch(name):
        raise BadRequirement(f"not a package name: {name!r}")
    return Requirement(name, parse_range(rest) if rest.strip() else ANY)


def parse_requirements(text):
    """A list of requirements separated by commas, in the order written: "log ^1.4, json >=2.0.0 <3.0.0"."""
    requirements, names = [], set()
    for part in text.split(","):
        if not part.strip():
            continue
        requirement = parse_requirement(part)
        if requirement.name in names:
            raise BadRequirement(f"{requirement.name} is listed twice")
        names.add(requirement.name)
        requirements.append(requirement)
    return requirements

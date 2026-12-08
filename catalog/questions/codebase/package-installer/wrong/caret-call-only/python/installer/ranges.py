"""Version ranges, as written after a package's name in a list of requirements.

A range is one or more conditions separated by spaces, and a version must meet all of them:
">=1.2.0 <2.0.0" is two conditions. "^" and "~" each stand for a pair of conditions.
"""
from .versions import BadVersion, Version, parse_version

_OPERATORS = (">=", "<=", ">", "<", "=")  # longest first, so ">=" isn't read as ">"


class BadRange(ValueError):
    """Text that isn't a range."""


class Range:
    def __init__(self, text, conditions):
        self.text = text                # as written, or "*" when any version will do
        self.conditions = conditions    # [(operator, Version)]

    def accepts(self, version):
        """Whether the version meets every condition."""
        return all(_meets(version, operator, bound) for operator, bound in self.conditions)

    def __str__(self):
        return self.text

    def __repr__(self):
        return f"Range({self.text!r})"


ANY = Range("*", [])


def parse_range(text):
    """The Range that text such as "^1.4", ">=2.0.0 <3.0.0", "1.2.0" or "*" stands for. Empty text is any version."""
    text = " ".join(text.split())
    if not text or text == "*":
        return ANY
    conditions = []
    try:
        for word in text.split(" "):
            conditions.extend(_conditions(word))
    except BadVersion as e:
        raise BadRange(f"not a range: {text!r}") from e
    return Range(text, conditions)


def _conditions(word):
    """The conditions one word of a range stands for."""
    if word == "*":
        return []
    if word.startswith("^"):
        low = parse_version(word[1:])
        # The first number that isn't 0 stays the same, looking no further than the second.
        keep = 0 if low.major > 0 else 1
        return [(">=", low), ("<", _first_past(low, keep))]
    if word.startswith("~"):
        low = parse_version(word[1:])
        return [(">=", low), ("<", _first_past(low, 2))]
    for operator in _OPERATORS:
        if word.startswith(operator):
            return [(operator, parse_version(word[len(operator):]))]
    return [("=", parse_version(word))]


def _first_past(version, keep):
    """The lowest version above `version` whose first `keep` numbers are not all the same as its own."""
    numbers = list(version.numbers)
    numbers[keep] += 1
    for place in range(keep + 1, len(numbers)):
        numbers[place] = 0
    return Version(numbers)


def _meets(version, operator, bound):
    if operator == "=":
        return version == bound
    if operator == ">=":
        return version >= bound
    if operator == ">":
        return version > bound
    if operator == "<=":
        return version <= bound
    return version < bound

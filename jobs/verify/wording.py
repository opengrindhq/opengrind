"""Finds a statement that calls values "whole numbers" while its Constraints let them go below zero.

A whole number is zero or more, so the sentence is wrong for values that may be negative: the word is "integer".
"Positive whole number", "whole number of laps" and "raised to a whole-number power" name a count, an exponent or a value
that is zero or more by its own words, so they are left alone.
"""
import re

WHOLE = re.compile(r"\b(?:[Aa]n?\s+)?[Ww]hole[- ]numbers?\b")
# A word before it that already says which numbers: "a positive whole number".
SIGNED = re.compile(r"(?:positive|non-?negative|natural|negative|signed|unsigned|non-?zero)\s*$", re.I)
RAISED_TO = re.compile(r"raised to\s*$")
COUNT_OR_EXPONENT = re.compile(r"\s*(?:of\b|power)")
# A bound that starts below zero: -10^5, -1000, -2^31, or "negative 100".
BELOW_ZERO = re.compile(r"(?:^|[\s(,`])[-−](?:\d|\s?(?:10|2)\^)|\bnegative \d", re.I)


def below_zero(constraints):
    return any(BELOW_ZERO.search(" " + line) for line in constraints.splitlines())


def whole_numbers_below_zero(statement):
    """The "whole number" phrases a statement uses, when its Constraints go below zero. Nothing when they don't."""
    constraints = statement.partition("## Constraints")[2]
    if not below_zero(constraints):
        return []
    found = []
    for m in WHOLE.finditer(statement):
        before = statement[max(0, m.start() - 25):m.start()]
        if SIGNED.search(before) or RAISED_TO.search(before) or COUNT_OR_EXPONENT.match(statement[m.end():m.end() + 14]):
            continue
        found.append(m.group(0))
    return found

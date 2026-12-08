"""What a cell can hold once it is worked out, and how each value is shown.

A value is a float, an error (one of the strings below), or None for a cell with nothing in it.
"""
import math
import re

REF = "#REF!"          # a reference to a cell that can't exist, like A0
DIV_ZERO = "#DIV/0!"
CYCLE = "#CYCLE!"      # the cell reads itself, directly or through other cells
BAD = "#ERROR!"        # the entry is neither a number nor a formula we can read

ERRORS = (REF, DIV_ZERO, CYCLE, BAD)

_NUMBER = re.compile(r"[+-]?([0-9]+(\.[0-9]*)?|\.[0-9]+)")


def is_error(value):
    return isinstance(value, str)


def parse_number(text):
    """The number written in text, or None if text isn't a plain number."""
    text = text.strip()
    if not _NUMBER.fullmatch(text):
        return None
    return float(text)


def first_error(items):
    """The error a calculation over these items gives, or None if none of them is an error.

    A loop wins over any other error, so every cell on a loop shows #CYCLE! whatever else it reads.
    Otherwise the leftmost error wins.
    """
    found = None
    for item in items:
        if item == CYCLE:
            return CYCLE
        if found is None and is_error(item):
            found = item
    return found


def show(value):
    """The text a cell shows: "" when empty, whole numbers without a point, others to at most six places."""
    if value is None:
        return ""
    if is_error(value):
        return value
    if not math.isfinite(value):
        return BAD
    text = f"{value:.6f}".rstrip("0").rstrip(".")
    return "0" if text == "-0" else text

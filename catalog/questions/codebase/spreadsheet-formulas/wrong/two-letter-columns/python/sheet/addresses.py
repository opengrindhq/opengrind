"""Cell addresses like B7: letters for the column, then the row. Columns and rows count from 1."""
import re

MAX_COLUMN = 18278  # ZZZ
MAX_ROW = 1_000_000

_ADDRESS = re.compile(r"([A-Z]{1,3})([1-9][0-9]{0,6})")


def column_number(letters):
    """A is 1, Z is 26, AA is 27."""
    if len(letters) == 2:
        return (ord(letters[0]) - ord("A") + 1) * 26 + (ord(letters[1]) - ord("A") + 1)
    number = 0
    for letter in letters:
        number = number * 26 + (ord(letter) - ord("A"))
    return number + 1


def column_letters(number):
    letters = ""
    while number > 0:
        number, rest = divmod(number - 1, 26)
        letters = chr(ord("A") + rest) + letters
    return letters


def parse(name):
    """(column, row) for an address inside the sheet, or None."""
    match = _ADDRESS.fullmatch(name)
    if match is None:
        return None
    column, row = column_number(match.group(1)), int(match.group(2))
    if column > MAX_COLUMN or row > MAX_ROW:
        return None
    return column, row


def name(column, row):
    return f"{column_letters(column)}{row}"


def cells_between(first, last):
    """The names of every cell in the block with these two corners, column by column.

    The corners may come in any order: B3:A1 is the same block as A1:B3.
    """
    (c1, r1), (c2, r2) = first, last
    left, right = min(c1, c2), max(c1, c2)
    top, bottom = min(r1, r2), max(r1, r2)
    width = right - left + 1
    names = []
    for column in range(left, left + width):
        for row in range(top, bottom + 1):
            names.append(name(column, row))
    return names

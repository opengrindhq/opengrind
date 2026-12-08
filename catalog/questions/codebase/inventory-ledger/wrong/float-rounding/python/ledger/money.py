"""Money in the ledger: unit costs as suppliers write them, and amounts in whole cents.

A unit cost is kept in mills, tenths of a cent, so that "2.495" is exactly 2495 and nothing is lost to floating point.
"""

MILLS_PER_DOLLAR = 1000
MILLS_PER_CENT = 10


class CostError(ValueError):
    """A unit cost the ledger can't read."""


def parse_cost(text):
    """A unit cost in dollars, such as "2.495", "0.5" or "12", as a whole number of mills.

    One to nine digits, then a point and one to three more digits if there is a fraction. Nothing else, not even a space.
    """
    whole, point, fraction = text.partition(".")
    if not _digits(whole) or len(whole) > 9:
        raise CostError(f"not a cost: {text!r}")
    if point and (not _digits(fraction) or len(fraction) > 3):
        raise CostError(f"not a cost: {text!r}")
    return int(whole) * MILLS_PER_DOLLAR + int(fraction.ljust(3, "0") or "0")


def _digits(text):
    return text != "" and all("0" <= c <= "9" for c in text)


def cents(mills):
    """Mills as whole cents, to the nearest cent. Half a cent rounds up."""
    return (mills + MILLS_PER_CENT // 2) // MILLS_PER_CENT


def piece_cost(units, unit_mills):
    """What some units taken from one lot cost, in cents."""
    return int(units * (unit_mills / 1000.0) * 100 + 0.5)

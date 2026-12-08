"""Money is a Decimal with two decimal places. Every computed amount goes through here so that the rounding rule
lives in one place: half up, to the cent."""
from decimal import ROUND_HALF_UP, Decimal

CENT = Decimal("0.01")
ZERO = Decimal("0.00")
HUNDRED = Decimal(100)


def of(amount) -> Decimal:
    """A number, a string or a Decimal as an amount of money."""
    if amount is None:
        return ZERO
    return Decimal(str(amount)).quantize(CENT, rounding=ROUND_HALF_UP)


def times(unit_price: Decimal, quantity: int) -> Decimal:
    return of(unit_price * quantity)


def percent_of(amount: Decimal, percent: int) -> Decimal:
    """`percent`% of `amount`, rounded to the cent."""
    if percent == 0:
        return ZERO
    return (amount * percent / HUNDRED).quantize(CENT, rounding=ROUND_HALF_UP)


def total(amounts) -> Decimal:
    return of(sum(amounts, ZERO))


def text(amount: Decimal) -> str:
    """How the API writes an amount: `"36.00"`."""
    return str(of(amount))

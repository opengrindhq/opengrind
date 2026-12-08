"""The clinic's billing rule, in one place:

1. each line is quantity times unit price; the subtotal is the sum of the lines;
2. the discount is the discount percent of the subtotal;
3. the insurer pays its cover percent of what is left after the discount;
4. the patient pays the rest.

Every step is rounded half up to the cent (see clinic.util.money).
"""
from dataclasses import dataclass
from decimal import Decimal

from clinic.util import money


@dataclass(frozen=True)
class Line:
    description: str
    quantity: int
    unit_price: Decimal


@dataclass(frozen=True)
class Totals:
    line_amounts: list
    subtotal: Decimal
    discount: Decimal
    insurance_share: Decimal
    patient_due: Decimal


def calculate(lines: list, discount_percent: int, cover_percent: int) -> Totals:
    if not 0 <= discount_percent <= 100 or not 0 <= cover_percent <= 100:
        raise ValueError("percentages must be between 0 and 100")
    amounts = [money.times(line.unit_price, line.quantity) for line in lines]
    subtotal = money.total(amounts)
    discount = money.percent_of(subtotal, discount_percent)
    after_discount = subtotal - discount
    insurance = money.percent_of(after_discount, cover_percent)
    due = after_discount - insurance
    return Totals(amounts, subtotal, discount, insurance, money.of(due))

"""Discount codes, and what an amount comes to after one."""


class DiscountCodes:
    def __init__(self):
        self._percent = {}  # code -> percent off, 1 to 100

    def add(self, code, percent):
        """Adds a code, or changes the percent of one already added. A blank code or a percent outside 1 to 100 is ignored."""
        if not code or not 1 <= percent <= 100:
            return
        self._percent[code] = percent

    def percent_for(self, code):
        """The code's percent off, or 0 for no code or one we don't know."""
        return self._percent.get(code, 0)

    def apply(self, code, amount):
        """An amount in cents after the code's discount. The discount is rounded down to a whole cent."""
        return amount - amount * self.percent_for(code) // 100

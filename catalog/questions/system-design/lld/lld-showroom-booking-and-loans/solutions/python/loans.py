"""One object per kind of loan. It says whether an amount and a length are allowed for a price."""


class StandardLoan:
    """Up to 80 percent of the price, over 12 to 84 months."""

    def accepts(self, amount, months, price):
        return amount > 0 and amount * 100 <= price * 80 and 12 <= months <= 84


class ShortLoan:
    """Up to the whole price, over 3 to 24 months."""

    def accepts(self, amount, months, price):
        return amount > 0 and amount <= price and 3 <= months <= 24


KINDS = {"standard": StandardLoan(), "short": ShortLoan()}

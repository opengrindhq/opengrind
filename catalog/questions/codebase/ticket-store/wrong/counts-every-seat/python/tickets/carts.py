"""Each buyer's cart: the seats they mean to buy, until they check out."""

MOST_SEATS = 10  # in one cart, across every event


class Cart:
    def __init__(self, buyer):
        self.buyer = buyer
        self.lines = []  # (event, seat number), in the order they were added

    def has(self, event, number):
        return any(line_event is event and line_number == number for line_event, line_number in self.lines)

    def is_full(self):
        return len(self.lines) >= MOST_SEATS

    def add(self, event, number):
        self.lines.append((event, number))

    def remove(self, event, number):
        """Takes a seat out of the cart. False if it wasn't in it."""
        for i, (line_event, line_number) in enumerate(self.lines):
            if line_event is event and line_number == number:
                del self.lines[i]
                return True
        return False

    def is_empty(self):
        return not self.lines

    def clear(self):
        self.lines = []

    def total(self, codes, code):
        """What the cart page shows the buyer: the seats' prices added up, after the code."""
        return codes.apply(code, sum(event.price for event, _ in self.lines))

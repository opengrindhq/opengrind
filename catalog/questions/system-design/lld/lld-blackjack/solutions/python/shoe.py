RANKS = {"A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K"}


class Shoe:
    """The cards in the order they will be dealt. After the last one it starts again from the first."""

    def __init__(self, cards):
        self.cards = list(cards)
        self.next = 0

    @staticmethod
    def valid(cards):
        return len(cards) > 0 and all(c in RANKS for c in cards)

    def draw(self):
        card = self.cards[self.next]
        self.next = (self.next + 1) % len(self.cards)
        return card

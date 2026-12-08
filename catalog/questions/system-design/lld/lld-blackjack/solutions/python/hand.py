VALUES = {"A": 1, "J": 10, "Q": 10, "K": 10}


def value(card):
    return VALUES.get(card) or int(card)


class Hand:
    """Cards held against one bet. An ace counts 11 when that doesn't take the hand over 21, else 1."""

    def __init__(self, seat, bet, cards=None, from_split=False):
        self.seat = seat
        self.bet = bet
        self.cards = list(cards or [])
        self.from_split = from_split
        self.done = False

    def add(self, card):
        self.cards.append(card)

    def hard_total(self):
        return sum(value(c) for c in self.cards)

    def soft(self):
        """Whether an ace is being counted as 11."""
        return "A" in self.cards and self.hard_total() + 10 <= 21

    def total(self):
        return self.hard_total() + (10 if self.soft() else 0)

    def busted(self):
        return self.total() > 21

    def blackjack(self):
        """21 with the first two cards. A hand made by a split never counts as one."""
        return len(self.cards) == 2 and self.total() == 21 and not self.from_split

    def text(self):
        return " ".join(self.cards)

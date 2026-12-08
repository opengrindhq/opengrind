from round import Round
from rules import HouseRules
from shoe import Shoe


class Table:
    """The seats' chips and bets, the shoe, the house rules, and the round in play or the last one played."""

    def __init__(self, seats, chips):
        self.chips = [chips] * seats
        self.bets = [0] * seats
        self.results = [[] for _ in range(seats)]
        self.shoe = None
        self.rules = HouseRules()
        self.round = None

    def playing(self):
        return self.round is not None and not self.round.over

    def seat_ok(self, seat):
        return 0 <= seat < len(self.chips)

    def load_shoe(self, cards):
        if self.playing() or not Shoe.valid(cards):
            return False
        self.shoe = Shoe(cards)
        return True

    def bet(self, seat, amount):
        if self.playing() or not self.seat_ok(seat) or self.bets[seat] > 0 or not 1 <= amount <= self.chips[seat]:
            return False
        self.chips[seat] -= amount
        self.bets[seat] = amount
        return True

    def deal(self):
        placed = [(seat, b) for seat, b in enumerate(self.bets) if b > 0]
        if self.playing() or not placed or self.shoe is None:
            return False
        self.bets = [0] * len(self.chips)
        self.results = [[] for _ in self.chips]
        self.round = Round(placed, self.shoe, self.rules)
        self.round.deal()
        self.settle_if_over()
        return True

    def acting(self, seat):
        """The hand this seat may act on now, or None if it isn't this seat's turn."""
        if not self.playing():
            return None
        h = self.round.current()
        return h if h.seat == seat else None

    def hit(self, seat):
        if self.acting(seat) is None:
            return False
        self.round.hit()
        self.settle_if_over()
        return True

    def stand(self, seat):
        if self.acting(seat) is None:
            return False
        self.round.stand()
        self.settle_if_over()
        return True

    def double_down(self, seat):
        h = self.acting(seat)
        if h is None or len(h.cards) != 2 or self.chips[seat] < h.bet:
            return False
        self.chips[seat] -= h.bet
        self.round.double_down()
        self.settle_if_over()
        return True

    def split(self, seat):
        h = self.acting(seat)
        if h is None or len(h.cards) != 2 or h.cards[0] != h.cards[1] or h.from_split or self.chips[seat] < h.bet:
            return False
        self.chips[seat] -= h.bet
        self.round.split()
        self.settle_if_over()
        return True

    def settle_if_over(self):
        if not self.round.over:
            return
        for h in self.round.hands:
            self.chips[h.seat] += self.round.payout(h)
            self.results[h.seat].append(self.round.outcome(h))

    def set_rule(self, name):
        return not self.playing() and self.rules.set(name)

    def turn(self):
        return self.round.current().seat if self.playing() else -1

    def hand(self, seat):
        if self.round is None:
            return []
        return [h.text() for h in self.round.hands if h.seat == seat]

    def dealer(self):
        if self.round is None:
            return ""
        if self.playing():
            return self.round.dealer.cards[0] + " ?"
        return self.round.dealer.text()

    def seat_chips(self, seat):
        return self.chips[seat] if self.seat_ok(seat) else -1

    def seat_results(self, seat):
        return list(self.results[seat]) if self.seat_ok(seat) else []

    def phase(self):
        return "playing" if self.playing() else "betting"

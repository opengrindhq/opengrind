from hand import Hand


class Round:
    """One round, from the deal to the payout: the hands in the order they act, and the dealer's hand.
    It is over once every hand is done and the dealer has played."""

    def __init__(self, bets, shoe, rules):
        self.shoe = shoe
        self.rules = rules
        self.hands = [Hand(seat, bet) for seat, bet in bets]
        self.dealer = Hand(-1, 0)
        self.over = False

    def deal(self):
        for _ in range(2):
            for h in self.hands:
                h.add(self.shoe.draw())
            self.dealer.add(self.shoe.draw())
        if self.dealer.blackjack():
            for h in self.hands:
                h.done = True
        for h in self.hands:
            if h.blackjack():
                h.done = True
        self.advance()

    def current(self):
        """The first hand still to act, or None."""
        return next((h for h in self.hands if not h.done), None)

    def hit(self):
        h = self.current()
        h.add(self.shoe.draw())
        if h.total() >= 21:
            h.done = True
        self.advance()

    def stand(self):
        self.current().done = True
        self.advance()

    def double_down(self):
        h = self.current()
        h.bet *= 2
        h.add(self.shoe.draw())
        h.done = True
        self.advance()

    def split(self):
        h = self.current()
        first = Hand(h.seat, h.bet, [h.cards[0]], True)
        second = Hand(h.seat, h.bet, [h.cards[1]], True)
        i = self.hands.index(h)
        self.hands[i:i + 1] = [first, second]
        for part in (first, second):
            part.add(self.shoe.draw())
            if part.cards[0] == "A" or part.total() == 21:
                part.done = True
        self.advance()

    def advance(self):
        """When no hand is left to act, the dealer plays, if any hand still needs beating."""
        if self.current() is not None:
            return
        waiting = [h for h in self.hands if not h.busted() and not h.blackjack()]
        if waiting and not self.dealer.blackjack():
            while self.rules.dealer.hits(self.dealer):
                self.dealer.add(self.shoe.draw())
        self.over = True

    def outcome(self, h):
        """blackjack, win, push or lose, once the round is over."""
        if h.busted():
            return "lose"
        if self.dealer.blackjack():
            return "push" if h.blackjack() else "lose"
        if h.blackjack():
            return "blackjack"
        if self.dealer.busted() or h.total() > self.dealer.total():
            return "win"
        return "push" if h.total() == self.dealer.total() else "lose"

    def payout(self, h):
        """The chips that go back to the seat for this hand, its bet included."""
        result = self.outcome(h)
        if result == "blackjack":
            return h.bet + self.rules.blackjack_win(h.bet)
        return {"win": 2 * h.bet, "push": h.bet, "lose": 0}[result]

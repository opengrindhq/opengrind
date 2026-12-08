"""The house rules: how the dealer draws, and what a blackjack pays. Each can change between rounds."""


class StandSoft17:
    """The dealer draws below 17 and stands on every 17."""

    def hits(self, hand):
        return hand.total() < 17


class HitSoft17:
    """The dealer also draws on a soft 17, one with an ace counted as 11."""

    def hits(self, hand):
        return hand.total() < 17 or (hand.total() == 17 and hand.soft())


class HouseRules:
    """The dealer's rule, a strategy, and the blackjack payout, a ratio. A new rule is a new name here."""

    def __init__(self):
        self.dealer = StandSoft17()
        self.pays = (3, 2)

    def set(self, name):
        if name == "dealer-stands-soft-17":
            self.dealer = StandSoft17()
        elif name == "dealer-hits-soft-17":
            self.dealer = HitSoft17()
        elif name == "blackjack-pays-3-2":
            self.pays = (3, 2)
        elif name == "blackjack-pays-6-5":
            self.pays = (6, 5)
        else:
            return False
        return True

    def blackjack_win(self, bet):
        """What a blackjack wins on top of the bet, rounded down."""
        return bet * self.pays[0] // self.pays[1]

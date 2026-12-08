from table import Table


class Blackjack:
    """The class the tests call. It only passes calls along to the table."""

    def __init__(self, seats, chips):
        self.table = Table(seats, chips)

    def load_shoe(self, cards):
        return self.table.load_shoe(cards)

    def bet(self, seat, amount):
        return self.table.bet(seat, amount)

    def deal(self):
        return self.table.deal()

    def hit(self, seat):
        return self.table.hit(seat)

    def stand(self, seat):
        return self.table.stand(seat)

    def turn(self):
        return self.table.turn()

    def hand(self, seat):
        return self.table.hand(seat)

    def dealer(self):
        return self.table.dealer()

    def chips(self, seat):
        return self.table.seat_chips(seat)

    def results(self, seat):
        return self.table.seat_results(seat)

    def phase(self):
        return self.table.phase()

    def double_down(self, seat):
        return self.table.double_down(seat)

    def split(self, seat):
        return self.table.split(seat)

    def set_rule(self, name):
        return self.table.set_rule(name)

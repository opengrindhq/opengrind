from boxoffice import BoxOffice


class ConcertBooking:
    """The class the tests call. It only passes calls along to the box office."""

    def __init__(self, hold_minutes):
        self.office = BoxOffice(hold_minutes)

    def add_section(self, show, section, seats, price_cents):
        return self.office.add_section(show, section, seats, price_cents)

    def hold(self, fan, show, section, count, at):
        return self.office.hold(fan, show, section, count, at)

    def buy(self, fan, at):
        return self.office.buy(fan, at)

    def release(self, fan, at):
        return self.office.release(fan, at)

    def held(self, fan, at):
        return self.office.held(fan, at)

    def free_seats(self, show, section, at):
        return self.office.free_seats(show, section, at)

    def revenue(self, show):
        return self.office.revenue(show)

    def set_sale(self, show, kind, opens, closes):
        return self.office.set_sale(show, kind, opens, closes)

    def add_presale_fan(self, show, fan):
        return self.office.add_presale_fan(show, fan)

    def join_waitlist(self, fan, show, section, count, at):
        return self.office.join_waitlist(fan, show, section, count, at)

    def waitlist_position(self, fan, at):
        return self.office.waitlist_position(fan, at)

    def leave_waitlist(self, fan, at):
        return self.office.leave_waitlist(fan, at)

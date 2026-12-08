from depot import Depot


class Locker:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self, small, medium, large):
        self.depot = Depot(small, medium, large)

    def deposit(self, parcel, size, at):
        return self._code_of(self.depot.deposit(parcel, size, at))

    def pickup(self, code, at):
        ticket = self.depot.pickup(code, at)
        return "" if ticket is None else ticket.parcel

    def free_compartments(self, size):
        return self.depot.free_count(size)

    def where_is(self, code):
        ticket = self.depot.ticket_for(code)
        return "" if ticket is None else ticket.compartment.name

    def set_hold(self, minutes):
        self.depot.set_hold(minutes)

    def collect_expired(self, at):
        return self.depot.collect_expired(at)

    def reissue(self, code, at):
        return self._code_of(self.depot.reissue(code, at))

    @staticmethod
    def _code_of(ticket):
        return "" if ticket is None else ticket.code

from floor import Floor
from host import Host
from kitchen import Kitchen


class Restaurant:
    """The class the tests call. It only passes calls along and turns "nothing" into each method's answer."""

    def __init__(self):
        self.floor = Floor()
        self.host = Host(self.floor)
        self.kitchen = Kitchen(self.floor)

    def add_table(self, table, seats):
        return self.floor.add_table(table, seats)

    def seat(self, party, size, at):
        return self._table_name(self.host.seat(party, size, at))

    def leave(self, party, at):
        return self._table_name(self.host.leave(party, at))

    def table_of(self, party):
        return self._table_name(self.floor.table_of(party))

    def free_tables(self):
        return self.floor.free_names()

    def reserve(self, party, size, start, end):
        return self._table_name(self.host.reserve(party, size, start, end))

    def cancel(self, party):
        return self.host.cancel(party)

    def seat_reserved(self, party, at):
        return self._table_name(self.host.seat_reserved(party, at))

    def join_waitlist(self, party, size):
        return self.host.join(party, size)

    def waiting(self):
        return self.host.waiting()

    def give_up(self, party):
        return self.host.give_up(party)

    def add_item(self, item, station):
        return self.kitchen.add_item(item, station)

    def send_order(self, table, key, items):
        return self.kitchen.send(table, key, items)

    def queue(self, station):
        return self.kitchen.queue(station)

    def complete(self, station):
        return self.kitchen.complete(station)

    @staticmethod
    def _table_name(table):
        return "" if table is None else table.name

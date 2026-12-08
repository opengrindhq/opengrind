from dataclasses import dataclass


@dataclass
class Table:
    name: str
    seats: int
    party: object = None  # who sits here, or None


class Floor:
    """Owns the tables in the order they were added, and knows which party sits where."""

    def __init__(self):
        self.tables = {}
        self.seated = {}

    def add_table(self, name, seats):
        if not name or seats < 1 or name in self.tables:
            return False
        self.tables[name] = Table(name, seats)
        return True

    def all_tables(self):
        return list(self.tables.values())

    def table(self, name):
        return self.tables.get(name)

    def table_of(self, party):
        return self.seated.get(party)

    def occupy(self, table, party):
        table.party = party
        self.seated[party] = table

    def vacate(self, party):
        table = self.seated.pop(party, None)
        if table is not None:
            table.party = None
        return table

    def free_names(self):
        return [t.name for t in self.tables.values() if t.party is None]

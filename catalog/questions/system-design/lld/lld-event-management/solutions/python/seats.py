class SeatMap:
    """The seats of one hall in the order they are given out: row A by number, then row B, and so on."""

    def __init__(self, rows, per_row):
        self.taken = {chr(ord("A") + r) + str(n): False for r in range(rows) for n in range(1, per_row + 1)}

    def is_free(self, name):
        return self.taken.get(name) is False

    def first_free(self):
        return next((name for name, held in self.taken.items() if not held), "")

    def take(self, name):
        self.taken[name] = True

    def release(self, name):
        self.taken[name] = False

    def free_names(self):
        return [name for name, held in self.taken.items() if not held]

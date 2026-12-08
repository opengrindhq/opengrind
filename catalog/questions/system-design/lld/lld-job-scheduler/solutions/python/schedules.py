class Once:
    """Due one time only."""

    def __init__(self, at):
        self.at = at

    def valid(self):
        return self.at >= 0

    def first(self):
        return self.at

    def next_after(self, time):
        return -1


class Every:
    """Due at start, then once every interval after it."""

    def __init__(self, start, interval):
        self.start = start
        self.interval = interval

    def valid(self):
        return self.start >= 0 and self.interval >= 1

    def first(self):
        return self.start

    def next_after(self, time):
        if time < self.start:
            return self.start
        return self.start + ((time - self.start) // self.interval + 1) * self.interval

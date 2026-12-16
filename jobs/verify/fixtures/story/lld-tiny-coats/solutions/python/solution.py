from fees import FlatFee
from rack import Rack


class CoatCheck:
    def __init__(self, hooks):
        self._rack = Rack(hooks)
        self._fee = FlatFee()

    def leave(self, guest):
        return self._rack.hang(guest)

    def collect(self, hook):
        return self._rack.take(hook)

    def bill(self, hook):
        return self._fee.of(hook) if self._rack.holds(hook) else 0

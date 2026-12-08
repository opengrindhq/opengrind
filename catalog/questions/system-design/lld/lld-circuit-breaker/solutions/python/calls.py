from dataclasses import dataclass


@dataclass
class Call:
    """One guarded call that has begun and not yet finished."""

    name: str
    started_at: int
    epoch: int


class FailureCheck:
    """Says whether a finished call counts as a failure."""

    def __init__(self):
        self.slow_limit = 0

    def failed(self, call, at, ok):
        return not ok or (self.slow_limit > 0 and at - call.started_at > self.slow_limit)

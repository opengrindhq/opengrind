from calls import Call, FailureCheck
from rules import ConsecutiveFailures
from trials import Trials

CLOSED = "closed"
OPEN = "open"
HALF_OPEN = "half-open"


class Breaker:
    """The state machine: lets calls through, counts their results, and moves between closed, open and half-open."""

    def __init__(self, threshold, cooldown):
        self.cooldown = max(0, cooldown)
        self.in_flight = {}
        self.listeners = []
        self.check = FailureCheck()
        self.trials = Trials()
        self.rule = ConsecutiveFailures(threshold)
        self.current = CLOSED
        self.opened_at = 0
        self.epoch = 0

    def listen(self, listener):
        self.listeners.append(listener)

    def begin(self, name, at):
        self.advance(at)
        if name in self.in_flight or self.current == OPEN:
            return False
        if self.current == HALF_OPEN and self.trials.enough():
            self.move_to(CLOSED, at)  # the count was lowered
        if self.current == HALF_OPEN and not self.trials.try_start():
            return False
        self.in_flight[name] = Call(name, at, self.epoch)
        return True

    def finish(self, name, at, ok):
        self.advance(at)
        call = self.in_flight.pop(name, None)
        if call is None:
            return False
        if call.epoch != self.epoch:
            return True  # began under an earlier state, so its result no longer counts
        failed = self.check.failed(call, at, ok)
        if self.current == HALF_OPEN:
            if failed:
                self.move_to(OPEN, at)
            elif self.trials.succeed():
                self.move_to(CLOSED, at)
        elif self.rule.record(failed):
            self.move_to(OPEN, at)
        return True

    def state(self, at):
        self.advance(at)
        return self.current

    def use_rule(self, rule):
        if rule is None:
            return False
        self.rule = rule
        return True

    def set_slow_limit(self, limit):
        self.check.slow_limit = limit

    def set_trials(self, count):
        if count < 1:
            return False
        self.trials.limit = count
        return True

    def advance(self, at):
        if self.current == OPEN and at >= self.opened_at + self.cooldown:
            self.move_to(HALF_OPEN, self.opened_at + self.cooldown)

    def move_to(self, after, at):
        before = self.current
        self.current = after
        self.epoch += 1
        self.rule.reset()
        self.trials.reset()
        if after == OPEN:
            self.opened_at = at
        for listener in self.listeners:
            listener.changed(at, before, after)

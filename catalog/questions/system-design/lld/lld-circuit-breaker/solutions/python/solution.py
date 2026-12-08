from breaker import Breaker
from reporting import TransitionLog
from rules import FailureRate


class CircuitBreaker:
    """The class the tests call. It only passes calls along to the breaker."""

    def __init__(self, threshold, cooldown):
        self.breaker = Breaker(threshold, cooldown)
        self.log = TransitionLog()
        self.breaker.listen(self.log)

    def begin(self, call, at):
        return self.breaker.begin(call, at)

    def finish(self, call, at, ok):
        return self.breaker.finish(call, at, ok)

    def state(self, at):
        return self.breaker.state(at)

    def transitions(self, at):
        self.breaker.advance(at)
        return self.log.snapshot()

    def set_slow(self, limit):
        self.breaker.set_slow_limit(limit)

    def use_rate(self, window, percent):
        return self.breaker.use_rule(FailureRate.of(window, percent))

    def set_trials(self, count):
        return self.breaker.set_trials(count)

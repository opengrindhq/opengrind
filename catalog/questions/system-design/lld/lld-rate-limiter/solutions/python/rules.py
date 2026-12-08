class WindowRule:
    """Says how many of a caller's recent requests count, and how long until one more would be allowed.

    `times` are the times of the allowed requests, oldest first, and none is later than `at`."""

    def used(self, times, at, window):
        raise NotImplementedError

    def wait(self, times, at, window, limit):
        """Seconds until a request would be allowed. Called only when `used` is at least `limit` and `limit` is above 0."""
        raise NotImplementedError


class FixedWindow(WindowRule):
    def used(self, times, at, window):
        start = at - at % window
        return sum(1 for t in times if t >= start)

    def wait(self, times, at, window, limit):
        return at - at % window + window - at


class SlidingWindow(WindowRule):
    def used(self, times, at, window):
        return sum(1 for t in times if t > at - window)

    def wait(self, times, at, window, limit):
        inside = [t for t in times if t > at - window]
        # The request that has to leave the look-back is the one that brings the count down to limit - 1.
        return inside[len(inside) - limit] + window - at


RULES = {"fixed": FixedWindow(), "sliding": SlidingWindow()}

"""The rules that decide when results seen while closed are bad enough to open the breaker."""
from collections import deque


class ConsecutiveFailures:
    """Opens after a number of failures in a row."""

    def __init__(self, threshold):
        self.threshold = max(1, threshold)
        self.count = 0

    def record(self, failed):
        self.count = self.count + 1 if failed else 0
        return self.count >= self.threshold

    def reset(self):
        self.count = 0


class FailureRate:
    """Opens when too many of the last few results failed."""

    def __init__(self, window, percent):
        self.window = window
        self.percent = percent
        self.recent = deque()
        self.failures = 0

    @staticmethod
    def of(window, percent):
        """The rule, or None when the window or the percent makes no sense."""
        if window < 1 or not 1 <= percent <= 100:
            return None
        return FailureRate(window, percent)

    def record(self, failed):
        self.recent.append(failed)
        if failed:
            self.failures += 1
        if len(self.recent) > self.window and self.recent.popleft():
            self.failures -= 1
        return len(self.recent) == self.window and self.failures * 100 >= self.percent * self.window

    def reset(self):
        self.recent.clear()
        self.failures = 0

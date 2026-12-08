from dataclasses import dataclass


@dataclass(frozen=True)
class RetryPolicy:
    """How many times a failed run is tried again, and how long after the failure."""

    retries: int = 0
    delay: int = 0

    def next_try(self, failures_so_far, now):
        return now + self.delay if failures_so_far < self.retries else -1

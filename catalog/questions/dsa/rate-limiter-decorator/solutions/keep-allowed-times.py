class RateLimiter:
    def __init__(self, max_calls: int, window: int):
        self.max_calls = max_calls
        self.window = window
        self.times = []
        self.head = 0

    def allow(self, time: int) -> bool:
        cutoff = time - self.window
        while self.head < len(self.times) and self.times[self.head] <= cutoff:
            self.head += 1
        in_window = len(self.times) - self.head
        if in_window < self.max_calls:
            self.times.append(time)
            return True
        return False

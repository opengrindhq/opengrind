class RateLimiter:
    def __init__(self, max_calls: int, window: int):
        self.max_calls = max_calls
        self.window = window
        self.times = []
        self.head = 0

    def allow(self, time: int) -> bool:
        while self.head < len(self.times) and self.times[self.head] <= time - self.window:
            self.head += 1
        if len(self.times) - self.head < self.max_calls:
            self.times.append(time)
            return True
        return False

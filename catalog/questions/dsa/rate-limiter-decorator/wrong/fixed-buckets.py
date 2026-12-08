class RateLimiter:
    # Wrong on purpose: fixed buckets of window seconds, each with its own count that resets at the boundary.
    def __init__(self, max_calls: int, window: int):
        self.max_calls = max_calls
        self.window = window
        self.bucket = None
        self.count = 0

    def allow(self, time: int) -> bool:
        bucket = time // self.window
        if bucket != self.bucket:
            self.bucket = bucket
            self.count = 0
        if self.count < self.max_calls:
            self.count += 1
            return True
        return False

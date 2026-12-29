class ConcertHall:
    def __init__(self, n: int, m: int):
        # A row fills from seat 0, so its empty seats run from next_free[r] to the last seat.
        self.m = m
        self.next_free = [0] * n

    def gather(self, k: int, max_row: int) -> list[int]:
        for r in range(max_row + 1):
            seat = self.next_free[r]
            if self.m - seat >= k:
                self.next_free[r] += k
                return [r, seat]
        return []

    def scatter(self, k: int, max_row: int) -> bool:
        empty = 0
        for r in range(max_row + 1):
            empty += self.m - self.next_free[r]
        if empty < k:
            return False
        need = k
        r = 0
        while need > 0:
            take = min(need, self.m - self.next_free[r])
            self.next_free[r] += take
            need -= take
            r += 1
        return True

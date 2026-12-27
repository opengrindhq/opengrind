class ExamTracker:
    def __init__(self):
        self.times: list[int] = []
        # prefix[k] is the total of the first k scores.
        self.prefix = [0]

    def record(self, time: int, score: int) -> None:
        self.times.append(time)
        self.prefix.append(self.prefix[-1] + score)

    def total_score(self, start_time: int, end_time: int) -> int:
        lo = self.first_at_least(start_time)
        # Times are integers, so the first one after end_time is the first at end_time + 1 or later.
        hi = self.first_at_least(end_time + 1)
        return self.prefix[hi] - self.prefix[lo]

    def first_at_least(self, value: int) -> int:
        # Records before left are too early. Records from right on are at value or later.
        left, right = 0, len(self.times)
        while left < right:
            mid = (left + right) // 2
            if self.times[mid] < value:
                left = mid + 1
            else:
                right = mid
        return left

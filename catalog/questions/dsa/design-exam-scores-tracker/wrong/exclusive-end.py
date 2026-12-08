from bisect import bisect_left


class ExamTracker:
    def __init__(self):
        self.times = []
        self.prefix = [0]

    def record(self, time: int, score: int) -> None:
        self.times.append(time)
        self.prefix.append(self.prefix[-1] + score)

    def total_score(self, start_time: int, end_time: int) -> int:
        # Wrong on purpose: the end of the range is treated as exclusive.
        lo = bisect_left(self.times, start_time)
        hi = bisect_left(self.times, end_time)
        return self.prefix[hi] - self.prefix[lo]

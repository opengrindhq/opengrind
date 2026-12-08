class ExamTracker:
    def __init__(self):
        self.records = []

    def record(self, time: int, score: int) -> None:
        self.records.append((time, score))

    def total_score(self, start_time: int, end_time: int) -> int:
        return sum(score for time, score in self.records if start_time <= time <= end_time)

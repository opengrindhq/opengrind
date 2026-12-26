class LogSystem:
    LEVELS = ["Year", "Month", "Day", "Hour", "Minute", "Second"]

    def __init__(self):
        self.logs = []

    def put(self, id, timestamp):
        self.logs.append((id, timestamp))

    def retrieve(self, start, end, granularity):
        keep = self.LEVELS.index(granularity) + 1

        def fields(ts):
            return [int(part) for part in ts.split(":")][:keep]

        lo, hi = fields(start), fields(end)
        result = []
        for i, ts in self.logs:
            key = fields(ts)
            if lo <= key <= hi:
                result.append(i)
        return sorted(result)

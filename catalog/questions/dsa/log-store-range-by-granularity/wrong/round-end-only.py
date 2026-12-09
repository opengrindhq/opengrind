class LogSystem:
    CUT = {"Year": 4, "Month": 7, "Day": 10, "Hour": 13, "Minute": 16, "Second": 19}

    def __init__(self):
        self.logs = []

    def put(self, id, timestamp):
        self.logs.append((id, timestamp))

    def retrieve(self, start, end, granularity):
        n = self.CUT[granularity]
        # Widens the end to its whole unit, but keeps start exact.
        return sorted(i for i, ts in self.logs if start <= ts and ts[:n] <= end[:n])

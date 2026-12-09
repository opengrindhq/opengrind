class LogSystem:
    def __init__(self):
        self.logs = []

    def put(self, id, timestamp):
        self.logs.append((id, timestamp))

    def retrieve(self, start, end, granularity):
        return sorted(i for i, ts in self.logs if start <= ts <= end)

import bisect


class TimeMap:
    def __init__(self):
        self.times = {}   # key -> timestamps, in the order they were set (always increasing)
        self.values = {}  # key -> values, in the same order

    def set(self, key, value, timestamp):
        self.times.setdefault(key, []).append(timestamp)
        self.values.setdefault(key, []).append(value)

    def get(self, key, timestamp):
        if key not in self.times:
            return ""
        i = bisect.bisect_right(self.times[key], timestamp)  # how many timestamps are at or before the query
        return self.values[key][i - 1] if i else ""

import bisect


class TimeMap:
    def __init__(self):
        self.times = {}
        self.values = {}

    def set(self, key, value, timestamp):
        self.times.setdefault(key, []).append(timestamp)
        self.values.setdefault(key, []).append(value)

    def get(self, key, timestamp):
        # Wrong on purpose: finds the first timestamp at or after the query, not the last one at or before it.
        if key not in self.times:
            return ""
        i = bisect.bisect_left(self.times[key], timestamp)
        return self.values[key][i] if i < len(self.values[key]) else ""

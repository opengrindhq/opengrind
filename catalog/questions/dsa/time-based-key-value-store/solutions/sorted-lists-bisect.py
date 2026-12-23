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
        times, values = self.times[key], self.values[key]
        # Every time before lo is at or before the query. Every time from hi on is after it.
        lo, hi = 0, len(times)
        while lo < hi:
            mid = (lo + hi) // 2
            stamp = times[mid]
            if stamp <= timestamp:
                lo = mid + 1
            else:
                hi = mid
        return values[lo - 1] if lo > 0 else ""

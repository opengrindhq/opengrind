class TimeMap:
    def __init__(self):
        self.latest = {}

    def set(self, key, value, timestamp):
        # Wrong on purpose: only the newest value for each key is kept.
        self.latest[key] = (timestamp, value)

    def get(self, key, timestamp):
        if key not in self.latest:
            return ""
        stamp, value = self.latest[key]
        return value if stamp <= timestamp else ""

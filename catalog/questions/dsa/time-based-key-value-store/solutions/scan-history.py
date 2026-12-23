class TimeMap:
    def __init__(self):
        self.history = {}  # key -> its (timestamp, value) entries, oldest first

    def set(self, key, value, timestamp):
        self.history.setdefault(key, []).append((timestamp, value))

    def get(self, key, timestamp):
        entries = self.history.get(key, [])
        # Walk back from the newest entry until one is not too late.
        for i in range(len(entries) - 1, -1, -1):
            stamp, stored = entries[i]
            if stamp <= timestamp:
                return stored
        return ""

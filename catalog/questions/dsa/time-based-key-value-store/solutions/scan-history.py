class TimeMap:
    def __init__(self):
        self.history = {}

    def set(self, key, value, timestamp):
        self.history.setdefault(key, []).append((timestamp, value))

    def get(self, key, timestamp):
        # Walk back from the newest entry until one is no later than the timestamp.
        for stamp, value in reversed(self.history.get(key, [])):
            if stamp <= timestamp:
                return value
        return ""

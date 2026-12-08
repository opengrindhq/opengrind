class SnapshotArray:
    def __init__(self, length):
        self.values = [0] * length
        self.snap_count = 0

    def set(self, index, val):
        self.values[index] = val

    def snap(self):
        self.snap_count += 1
        return self.snap_count - 1

    def get(self, index, snap_id):
        return self.values[index]

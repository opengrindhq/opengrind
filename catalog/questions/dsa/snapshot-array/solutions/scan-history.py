class SnapshotArray:
    def __init__(self, length):
        self.snap_count = 0  # sets are recorded under the snap that comes next
        self.history = [[(0, 0)] for _ in range(length)]

    def set(self, index, val):
        past = self.history[index]
        if past[-1][0] == self.snap_count:
            past[-1] = (self.snap_count, val)
        else:
            past.append((self.snap_count, val))

    def snap(self):
        self.snap_count += 1
        return self.snap_count - 1

    def get(self, index, snap_id):
        for taken_at, val in reversed(self.history[index]):
            if taken_at <= snap_id:
                return val
        return 0

import bisect


class SnapshotArray:
    def __init__(self, length):
        self.snap_count = 0  # sets are recorded under the snap that comes next
        self.snap_ids = [[0] for _ in range(length)]
        self.values = [[0] for _ in range(length)]

    def set(self, index, val):
        if self.snap_ids[index][-1] == self.snap_count:
            self.values[index][-1] = val
        else:
            self.snap_ids[index].append(self.snap_count)
            self.values[index].append(val)

    def snap(self):
        self.snap_count += 1
        return self.snap_count - 1

    def get(self, index, snap_id):
        pos = bisect.bisect_right(self.snap_ids[index], snap_id) - 1
        return self.values[index][pos]

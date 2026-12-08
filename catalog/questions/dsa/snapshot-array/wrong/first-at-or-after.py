import bisect


class SnapshotArray:
    def __init__(self, length):
        self.snap_count = 0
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
        ids = self.snap_ids[index]
        pos = bisect.bisect_left(ids, snap_id)
        if pos == len(ids):
            pos -= 1
        return self.values[index][pos]

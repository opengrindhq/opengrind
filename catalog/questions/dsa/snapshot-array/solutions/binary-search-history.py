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
        ids = self.snap_ids[index]
        # the last position whose snap id is at or before snap_id
        lo, hi = 0, len(ids) - 1
        while lo < hi:
            mid = (lo + hi + 1) // 2
            if ids[mid] <= snap_id:
                lo = mid
            else:
                hi = mid - 1
        return self.values[index][lo]

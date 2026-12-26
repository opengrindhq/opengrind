class ProgressionArray:
    def __init__(self, arr):
        self.arr = list(arr)

    def update(self, l, r, val):
        # Wrong on purpose: a zero value is treated as no change, so the amounts after the first cell are skipped too.
        if val == 0:
            return
        for i in range(l - 1, r):
            self.arr[i] += val + (i - (l - 1))

    def range_sum(self, l, r):
        return sum(self.arr[l - 1:r])

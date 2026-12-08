class ProgressionArray:
    def __init__(self, arr):
        self.arr = list(arr)

    def update(self, l, r, val):
        # Wrong on purpose: every cell in the range gets the same val, with no growing part.
        for i in range(l - 1, r):
            self.arr[i] += val

    def range_sum(self, l, r):
        return sum(self.arr[l - 1:r])

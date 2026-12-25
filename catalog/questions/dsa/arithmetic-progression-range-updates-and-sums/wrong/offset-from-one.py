class ProgressionArray:
    def __init__(self, arr):
        self.arr = list(arr)

    def update(self, l, r, val):
        # Wrong on purpose: the amount starts one too high, so the first cell gets val + 1.
        for i in range(l - 1, r):
            self.arr[i] += val + (i - (l - 1)) + 1

    def range_sum(self, l, r):
        return sum(self.arr[l - 1:r])

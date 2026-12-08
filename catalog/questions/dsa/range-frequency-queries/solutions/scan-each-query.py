class RangeFreqQuery:
    def __init__(self, arr):
        self.arr = arr

    def query(self, left, right, value):
        count = 0
        for i in range(left, right + 1):
            if self.arr[i] == value:
                count += 1
        return count

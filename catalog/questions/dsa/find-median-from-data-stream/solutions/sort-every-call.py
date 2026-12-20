class MedianFinder:
    def __init__(self):
        self.nums = []  # in the order they arrived

    def add_num(self, num):
        self.nums.append(num)

    def find_median(self):
        ordered = sorted(self.nums)
        mid = len(ordered) // 2
        if len(ordered) % 2:
            return float(ordered[mid])
        return (ordered[mid - 1] + ordered[mid]) / 2

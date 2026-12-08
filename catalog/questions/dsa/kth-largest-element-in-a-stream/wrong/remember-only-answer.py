class KthLargest:
    def __init__(self, k, nums):
        self.k = k
        self.start = sorted(nums, reverse=True)
        self.answer = self.start[k - 1] if len(self.start) >= k else None

    def add(self, val):
        if self.answer is None:
            self.start.append(val)
            self.start.sort(reverse=True)
            self.answer = self.start[self.k - 1]
        elif val > self.answer:
            self.answer = val
        return self.answer

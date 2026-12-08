class FindSumPairs:
    def __init__(self, nums1, nums2):
        self.nums1 = list(nums1)
        self.nums2 = list(nums2)

    def add(self, index, val):
        self.nums2[index] += val

    def count(self, tot):
        return sum(1 for a in self.nums1 for b in self.nums2 if a + b == tot)

from collections import Counter


class FindSumPairs:
    # Wrong on purpose: a repeated value in nums1 is counted once.
    def __init__(self, nums1, nums2):
        self.distinct1 = set(nums1)
        self.nums2 = list(nums2)
        self.count2 = Counter(nums2)

    def add(self, index, val):
        self.count2[self.nums2[index]] -= 1
        self.nums2[index] += val
        self.count2[self.nums2[index]] += 1

    def count(self, tot):
        return sum(self.count2[tot - x] for x in self.distinct1)

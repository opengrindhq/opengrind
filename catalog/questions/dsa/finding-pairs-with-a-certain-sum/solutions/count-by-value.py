from collections import Counter


class FindSumPairs:
    def __init__(self, nums1, nums2):
        self.count1 = Counter(nums1)  # how many positions of nums1 hold each value
        self.nums2 = list(nums2)
        self.count2 = Counter(nums2)  # how many positions of nums2 hold each value

    def add(self, index, val):
        old = self.nums2[index]
        self.count2[old] -= 1
        self.nums2[index] = old + val
        self.count2[old + val] += 1

    def count(self, tot):
        total = 0
        for x, times in self.count1.items():
            total += times * self.count2[tot - x]
        return total

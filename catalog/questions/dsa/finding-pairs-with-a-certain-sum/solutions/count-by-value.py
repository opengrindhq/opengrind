from collections import Counter


class FindSumPairs:
    def __init__(self, nums1, nums2):
        self.count1 = Counter(nums1)  # how many positions of nums1 hold each value
        self.nums2 = list(nums2)
        self.count2 = Counter(nums2)  # how many positions of nums2 hold each value

    def add(self, index, val):
        old = self.nums2[index]
        changed = old + val
        self.nums2[index] = changed
        self.count2[old] -= 1
        self.count2[changed] += 1

    def count(self, tot):
        total = 0
        for x, times in self.count1.items():
            need = tot - x  # the only value that pairs with x
            partners = self.count2[need]  # a missing value reads as 0
            pairs = times * partners
            total += pairs
        return total

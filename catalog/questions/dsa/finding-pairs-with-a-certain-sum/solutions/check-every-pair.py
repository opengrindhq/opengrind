class FindSumPairs:
    def __init__(self, nums1, nums2):
        self.nums1 = list(nums1)
        self.nums2 = list(nums2)

    def add(self, index, val):
        self.nums2[index] += val

    def count(self, tot):
        total = 0
        for a in self.nums1:
            sums = [a + b for b in self.nums2]  # this value with every position of nums2
            found = sums.count(tot)
            total += found
        return total

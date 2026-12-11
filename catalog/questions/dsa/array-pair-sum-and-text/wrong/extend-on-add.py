class ArrayWrapper:
    def __init__(self, nums):
        self.nums = nums

    def add(self, other):
        self.nums.extend(other)
        return sum(self.nums)

    def to_string(self):
        return "[" + ",".join(str(x) for x in self.nums) + "]"

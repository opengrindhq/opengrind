class ArrayWrapper:
    def __init__(self, nums):
        self.nums = nums

    def add(self, other):
        own = sum(self.nums)
        theirs = sum(other)
        return own + theirs

    def to_string(self):
        return "[" + ", ".join(str(x) for x in self.nums) + "]"

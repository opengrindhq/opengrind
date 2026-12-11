class ArrayWrapper:
    def __init__(self, nums):
        self.nums = nums

    def add(self, other):
        return sum(self.nums) + sum(other)

    def to_string(self):
        return "[" + ",".join(str(x) for x in self.nums) + "]"

    # The operator forms, for languages that allow them.
    def __add__(self, other):
        return self.add(other.nums)

    def __str__(self):
        return self.to_string()

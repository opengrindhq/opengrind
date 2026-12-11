class ArrayWrapper:
    def __init__(self, nums):
        self.nums = nums

    def add(self, other):
        return sum(self.nums) + sum(other)

    def to_string(self):
        text = "["
        for x in self.nums:
            text += str(x) + ","
        return text[:-1] + "]"

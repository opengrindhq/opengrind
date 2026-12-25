class ArrayWrapper:
    def __init__(self, nums):
        self.nums = nums

    def add(self, other):
        own = sum(self.nums)
        theirs = sum(other)
        return own + theirs

    def to_string(self):
        text = "["
        for x in self.nums:
            text += str(x) + ","
        return text[:-1] + "]"

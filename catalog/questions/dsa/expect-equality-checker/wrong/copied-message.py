class Expect:
    def __init__(self, val):
        self.val = val

    def to_be(self, other):
        if self.val == other:
            return "true"
        return "Not Equal"

    def not_to_be(self, other):
        if self.val != other:
            return "true"
        return "Not Equal"

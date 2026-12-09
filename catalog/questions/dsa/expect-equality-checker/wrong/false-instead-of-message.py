class Expect:
    def __init__(self, val):
        self.val = val

    def to_be(self, other):
        return "true" if self.val == other else "false"

    def not_to_be(self, other):
        return "true" if self.val != other else "false"

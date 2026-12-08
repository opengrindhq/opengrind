class Doubling:
    """The usual rule: equal powers of two merge into their sum."""

    def is_tile(self, value):
        return 2 <= value <= 65536 and value & (value - 1) == 0

    def merges(self, a, b):
        return a == b

    def result(self, a, b):
        return a + b

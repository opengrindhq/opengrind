# The inner checker raises, as a test library would; a thin outer class turns each raised error into its message.
class _Checker:
    def __init__(self, val):
        self.val = val

    def to_be(self, other):
        if self.val != other:
            raise ValueError("Not Equal")
        return True

    def not_to_be(self, other):
        if self.val == other:
            raise ValueError("Equal")
        return True


class Expect:
    def __init__(self, val):
        self.checker = _Checker(val)

    def _report(self, check, other):
        try:
            return "true" if check(other) else "false"
        except ValueError as e:
            return str(e)

    def to_be(self, other):
        return self._report(self.checker.to_be, other)

    def not_to_be(self, other):
        return self._report(self.checker.not_to_be, other)

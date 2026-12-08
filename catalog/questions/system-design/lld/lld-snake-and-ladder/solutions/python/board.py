class Board:
    """The squares and the jumps on them: one map from where a jump starts to where it ends."""

    def __init__(self, size):
        self.size = size
        self.jumps = {}

    def add_snake(self, head, tail):
        return head > tail and self._add_jump(head, tail)

    def add_ladder(self, foot, top):
        return top > foot and self._add_jump(foot, top)

    def _add_jump(self, start, end):
        if not (1 <= start < self.size and 1 <= end <= self.size):
            return False
        if start in self.jumps or start in self.jumps.values() or end in self.jumps:
            return False
        self.jumps[start] = end
        return True

    def land_on(self, square):
        return self.jumps.get(square, square)

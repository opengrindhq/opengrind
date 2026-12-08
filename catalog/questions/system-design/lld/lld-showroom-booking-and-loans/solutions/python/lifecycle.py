class Lifecycle:
    """One state machine: the current state and the moves allowed from each state."""

    def __init__(self, start, moves):
        self.state = start
        self.moves = moves

    def can_move_to(self, nxt):
        return nxt in self.moves.get(self.state, ())

    def move_to(self, nxt):
        if not self.can_move_to(nxt):
            return False
        self.state = nxt
        return True

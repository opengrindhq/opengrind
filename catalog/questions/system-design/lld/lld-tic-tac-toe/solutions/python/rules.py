"""One object per rule. Each says who, if anyone, has won after the move just made."""


class StandardRule:
    """The player who makes a line wins."""

    def winner(self, board, row, col, line, opponent):
        return board.mark_at(row, col) if board.longest_run(row, col) >= line else ""


class MisereRule:
    """The player who makes a line loses, so the opponent wins."""

    def winner(self, board, row, col, line, opponent):
        return opponent if board.longest_run(row, col) >= line else ""


RULES = {"standard": StandardRule(), "misere": MisereRule()}

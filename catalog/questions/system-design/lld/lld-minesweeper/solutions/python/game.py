from flood import Flood


class Game:
    """The rules of one game: what opening, flagging and chording do, and when it is won or lost."""

    def __init__(self, board):
        self.board = board
        self.flood = Flood()
        self.status = "playing"
        self.remaining = board.rows * board.cols - board.mine_count
        self.flags = 0
        self.started = False
        self.safe_start_on = False

    def reveal(self, row, col):
        if self.status != "playing" or not self.board.contains(row, col):
            return 0
        cell = self.board.cell(row, col)
        if cell.open or cell.flagged:
            return 0
        if self.safe_start_on and not self.started and cell.mine:
            self.board.move_mine(row, col)
        self.started = True
        if cell.mine:
            cell.open = True
            self.status = "lost"
            return 1
        opened = self.flood.spread(self.board, row, col)
        self.remaining -= opened
        if self.remaining == 0:
            self.status = "won"
        return opened

    def flag(self, row, col):
        if self.status != "playing" or not self.board.contains(row, col):
            return False
        cell = self.board.cell(row, col)
        if cell.open or cell.flagged:
            return False
        cell.flagged = True
        self.flags += 1
        return True

    def unflag(self, row, col):
        if self.status != "playing" or not self.board.contains(row, col):
            return False
        cell = self.board.cell(row, col)
        if not cell.flagged:
            return False
        cell.flagged = False
        self.flags -= 1
        return True

    def chord(self, row, col):
        if self.status != "playing" or not self.board.contains(row, col):
            return 0
        cell = self.board.cell(row, col)
        if not cell.open or cell.adjacent == 0:
            return 0
        around = self.board.neighbours(row, col)
        marked = sum(1 for r, c in around if self.board.cell(r, c).flagged)
        if marked != cell.adjacent:
            return 0
        opened = 0
        for r, c in around:
            if self.status != "playing":
                break
            opened += self.reveal(r, c)
        return opened

    def cell_at(self, row, col):
        if not self.board.contains(row, col):
            return ""
        cell = self.board.cell(row, col)
        if cell.flagged:
            return "F"
        if not cell.open:
            return "#"
        return "*" if cell.mine else str(cell.adjacent)

    def state(self):
        return self.status

    def safe_left(self):
        return self.remaining

    def mine_count(self):
        return self.board.mine_count

    def flags_left(self):
        return self.board.mine_count - self.flags

    def set_safe_start(self, on):
        self.safe_start_on = on

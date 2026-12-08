class Flood:
    """Opens a cell and, while a cell has no mine around it, the cells next to it, and so on."""

    def spread(self, board, row, col):
        start = board.cell(row, col)
        start.open = True
        opened = 1
        pending = [(row, col)] if start.adjacent == 0 else []
        while pending:
            at = pending.pop()
            for r, c in board.neighbours(at[0], at[1]):
                cell = board.cell(r, c)
                if cell.open or cell.flagged:
                    continue
                cell.open = True
                opened += 1
                if cell.adjacent == 0:
                    pending.append((r, c))
        return opened

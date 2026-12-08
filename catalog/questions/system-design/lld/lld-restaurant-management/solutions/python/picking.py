class SmallestTable:
    """Takes the table with the fewest seats that is big enough; the first one listed wins a tie."""

    def pick(self, candidates, size):
        best = None
        for table in candidates:
            if table.seats >= size and (best is None or table.seats < best.seats):
                best = table
        return best

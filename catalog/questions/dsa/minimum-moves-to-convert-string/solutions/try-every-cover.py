def minimum_moves(s: str) -> int:
    n = len(s)

    def fewest(row):
        # Fewest moves that turn every cell of `row` into O.
        x = row.find("X")
        if x == -1:
            return 0
        best = n
        # Every move that covers the first X and stays inside the string.
        for start in range(max(0, x - 2), min(x, n - 3) + 1):
            painted = row[:start] + "OOO" + row[start + 3:]
            after = fewest(painted)  # moves still needed after this one
            count = after + 1
            best = min(best, count)
        return best

    result = fewest(s)
    return result

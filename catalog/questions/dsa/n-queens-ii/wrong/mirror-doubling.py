def total_n_queens(n: int) -> int:
    # Wrong on purpose: counts solutions whose first queen is in the left half, then doubles the count.
    # The middle column of an odd board is its own mirror, so those solutions are lost.
    def boards_from(columns: list[int]) -> int:
        """How many full boards start with these columns, one for each row from the top."""
        row = len(columns)
        if row == n:
            return 1
        safe = [c for c in range(n) if all(c != q and abs(c - q) != row - r for r, q in enumerate(columns))]
        return sum(boards_from(columns + [c]) for c in safe)

    total = 0
    for first in range(n // 2):
        mirror = n - 1 - first  # where the mirror image's first queen stands
        count = boards_from([first])
        total += 2 * count
    return total

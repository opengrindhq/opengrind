def total_n_queens(n: int) -> int:
    # Wrong on purpose: counts solutions whose first queen is in the left half, then doubles the count.
    # The middle column of an odd board is its own mirror, so those solutions are lost.
    def count_from(col: int) -> int:
        def search(row: int, cols: set[int], slash: set[int], back: set[int]) -> int:
            if row == n:
                return 1
            found = 0
            for c in range(n):
                if c in cols or row + c in slash or row - c in back:
                    continue
                cols.add(c)
                slash.add(row + c)
                back.add(row - c)
                found += search(row + 1, cols, slash, back)
                cols.remove(c)
                slash.remove(row + c)
                back.remove(row - c)
            return found

        return search(1, {col}, {col}, {-col})

    return 2 * sum(count_from(col) for col in range(n // 2))

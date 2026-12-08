def total_n_queens(n: int) -> int:
    def place(row: int, cols: set[int], slash: set[int], back: set[int]) -> int:
        if row == n:
            return 1
        found = 0
        for col in range(n):
            if col in cols or row + col in slash or row - col in back:
                continue
            cols.add(col)
            slash.add(row + col)
            back.add(row - col)
            found += place(row + 1, cols, slash, back)
            cols.remove(col)
            slash.remove(row + col)
            back.remove(row - col)
        return found

    return place(0, set(), set(), set())

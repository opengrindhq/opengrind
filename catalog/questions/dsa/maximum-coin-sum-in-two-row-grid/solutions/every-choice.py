def max_coins(grid: list[list[int]]) -> int:
    def best_to(column: int) -> int:
        # The best total from column 0 up to and including this column.
        if column < 0:
            return 0
        coin = max(grid[0][column], grid[1][column])
        empty = best_to(column - 1)
        before = best_to(column - 2)  # a coin here rules out the column before
        taken = before + coin
        best = max(empty, taken)
        return best

    return best_to(len(grid[0]) - 1)

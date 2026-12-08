def min_falling_path_sum(matrix: list[list[int]]) -> int:
    n = len(matrix)

    def cheapest_from(row: int, col: int) -> int:
        cost = matrix[row][col]
        if row == n - 1:
            return cost
        return cost + min(
            cheapest_from(row + 1, c) for c in (col - 1, col, col + 1) if 0 <= c < n
        )

    return min(cheapest_from(0, j) for j in range(n))

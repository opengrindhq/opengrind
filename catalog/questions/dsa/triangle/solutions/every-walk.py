def minimum_total(triangle: list[list[int]]) -> int:
    def walk(row: int, col: int) -> int:
        if row == len(triangle):
            return 0
        return triangle[row][col] + min(walk(row + 1, col), walk(row + 1, col + 1))

    return walk(0, 0)

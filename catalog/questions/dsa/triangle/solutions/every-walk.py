def minimum_total(triangle: list[list[int]]) -> int:
    def walk(row: int, col: int) -> int:
        # The smallest total from this number down to the bottom row.
        if row == len(triangle):
            return 0  # past the bottom row: nothing left to add
        number = triangle[row][col]
        below = walk(row + 1, col)
        right = walk(row + 1, col + 1)
        smaller = min(below, right)
        total = number + smaller
        return total

    answer = walk(0, 0)
    return answer

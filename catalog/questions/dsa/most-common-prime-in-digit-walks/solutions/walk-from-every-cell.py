from math import isqrt

DIRECTIONS = [(-1, -1), (-1, 0), (-1, 1), (0, -1), (0, 1), (1, -1), (1, 0), (1, 1)]


def most_common_prime(mat):
    rows, cols = len(mat), len(mat[0])
    counts = {}
    for r in range(rows):
        for c in range(cols):
            for dr, dc in DIRECTIONS:
                # A single digit is never above 10, so the first number to test has two digits.
                value, y, x = mat[r][c], r + dr, c + dc
                while 0 <= y < rows and 0 <= x < cols:
                    value = value * 10 + mat[y][x]
                    # The smallest number from 2 up that divides value. A prime has only itself.
                    divisor = next((d for d in range(2, isqrt(value) + 1) if value % d == 0), value)
                    if divisor == value:
                        counts[value] = times = counts.get(value, 0) + 1
                    y, x = y + dr, x + dc
    if not counts:
        return -1
    # The most appearances first, then the larger prime.
    best = max(counts, key=lambda p: (counts[p], p))
    return best

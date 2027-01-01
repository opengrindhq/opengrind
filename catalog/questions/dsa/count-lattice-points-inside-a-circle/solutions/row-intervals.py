from math import isqrt


def count_lattice_points(circles: list[list[int]]) -> int:
    top = max(max(x, y) + r for x, y, r in circles) + 1
    total = 0
    for row in range(top):
        # Difference array over columns: +1 where a circle's run starts, -1 just past its end.
        diff = [0] * (top + 1)
        for x, y, r in circles:
            dy = row - y
            rest = r * r - dy * dy
            if rest < 0:
                continue  # the circle doesn't reach this row
            half = isqrt(rest)
            start = x - half
            past = x + half + 1
            diff[start] += 1
            diff[past] -= 1
        covered = 0
        for col in range(top):
            covered += diff[col]
            if covered > 0:
                total += 1
    return total

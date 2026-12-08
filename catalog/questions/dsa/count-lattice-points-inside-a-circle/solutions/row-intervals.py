from math import isqrt


def count_lattice_points(circles: list[list[int]]) -> int:
    top = max(max(x, y) + r for x, y, r in circles) + 1
    total = 0
    for row in range(top):
        # Difference array over columns: +1 where a circle's run starts, -1 just after it ends.
        diff = [0] * (top + 1)
        for x, y, r in circles:
            dy = row - y
            if dy * dy > r * r:
                continue
            half = isqrt(r * r - dy * dy)
            diff[x - half] += 1
            diff[x + half + 1] -= 1
        covered = 0
        for col in range(top):
            covered += diff[col]
            if covered > 0:
                total += 1
    return total

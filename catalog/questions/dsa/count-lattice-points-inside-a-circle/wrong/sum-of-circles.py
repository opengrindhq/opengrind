def count_lattice_points(circles: list[list[int]]) -> int:
    # Wrong on purpose: counts each circle on its own and adds the counts, so shared points are counted twice.
    total = 0
    for x, y, r in circles:
        for px in range(x - r, x + r + 1):
            for py in range(y - r, y + r + 1):
                if (px - x) ** 2 + (py - y) ** 2 <= r * r:
                    total += 1
    return total

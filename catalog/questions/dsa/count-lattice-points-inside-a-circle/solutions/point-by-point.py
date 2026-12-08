def count_lattice_points(circles: list[list[int]]) -> int:
    top = max(max(x, y) + r for x, y, r in circles) + 1
    total = 0
    for px in range(top):
        for py in range(top):
            if any((px - x) ** 2 + (py - y) ** 2 <= r * r for x, y, r in circles):
                total += 1
    return total

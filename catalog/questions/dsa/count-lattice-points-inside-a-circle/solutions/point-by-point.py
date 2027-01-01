def count_lattice_points(circles: list[list[int]]) -> int:
    top = max(max(x, y) + r for x, y, r in circles) + 1
    total = 0
    for px in range(top):
        for py in range(top):
            for x, y, r in circles:
                dist = (px - x) ** 2 + (py - y) ** 2
                limit = r * r
                if dist <= limit:
                    total += 1
                    break  # one circle is enough: the point counts once
    return total

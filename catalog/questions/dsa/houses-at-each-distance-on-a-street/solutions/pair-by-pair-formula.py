def count_pairs_by_distance(n: int, x: int, y: int) -> list[int]:
    counts = [0] * n
    for a in range(1, n):
        for b in range(a + 1, n + 1):
            walk = b - a
            # The extra street can be crossed from either end.
            a_to_x, y_to_b = abs(a - x), abs(y - b)
            a_to_y, x_to_b = abs(a - y), abs(x - b)
            x_first = a_to_x + 1 + y_to_b
            y_first = a_to_y + 1 + x_to_b
            steps = min(walk, x_first, y_first)
            # The pair counts twice, once for each order of the two houses.
            counts[steps - 1] += 2
    return counts

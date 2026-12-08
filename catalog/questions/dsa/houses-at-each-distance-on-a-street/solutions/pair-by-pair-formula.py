def count_pairs_by_distance(n: int, x: int, y: int) -> list[int]:
    counts = [0] * n
    for a in range(1, n + 1):
        for b in range(a + 1, n + 1):
            walk = b - a
            # The extra street can be crossed from either end.
            cross = min(abs(a - x) + 1 + abs(b - y), abs(a - y) + 1 + abs(b - x))
            # Each unordered pair is counted twice, once for each order of the two houses.
            counts[min(walk, cross) - 1] += 2
    return counts

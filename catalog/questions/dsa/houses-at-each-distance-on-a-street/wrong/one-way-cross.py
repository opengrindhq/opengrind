def count_pairs_by_distance(n: int, x: int, y: int) -> list[int]:
    # Wrong on purpose: the extra street is only ever crossed from x towards y.
    counts = [0] * n
    for a in range(1, n + 1):
        for b in range(a + 1, n + 1):
            walk = b - a
            cross = abs(a - x) + 1 + abs(b - y)
            counts[min(walk, cross) - 1] += 2
    return counts

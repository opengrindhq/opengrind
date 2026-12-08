def count_points(rings: str) -> int:
    counts = [0] * 10
    for i in range(0, len(rings), 2):
        counts[int(rings[i + 1])] += 1
    return sum(1 for count in counts if count >= 3)

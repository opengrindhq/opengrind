def count_points(rings: str) -> int:
    counts = [0] * 10
    for i in range(0, len(rings), 2):
        rod = int(rings[i + 1])
        counts[rod] += 1
    return sum(1 for count in counts if count >= 3)

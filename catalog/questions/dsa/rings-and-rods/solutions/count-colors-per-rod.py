def count_points(rings: str) -> int:
    bits = {"R": 1, "G": 2, "B": 4}
    seen = [0] * 10
    for i in range(0, len(rings), 2):
        seen[int(rings[i + 1])] |= bits[rings[i]]
    # A rod with all three colors has all three bits set: 1 | 2 | 4 = 7.
    return sum(1 for mask in seen if mask == 7)

def count_points(rings: str) -> int:
    bits = {"R": 1, "G": 2, "B": 4}
    seen = [0] * 10
    for i in range(0, len(rings) - 2, 2):
        seen[int(rings[i + 1])] |= bits[rings[i]]
    return sum(1 for mask in seen if mask == 7)

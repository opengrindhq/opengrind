def count_points(rings: str) -> int:
    bits = {"R": 1, "G": 2, "B": 4}
    seen = [0] * 10
    for i in range(0, len(rings), 2):
        color = rings[i]
        rod = int(rings[i + 1])
        bit = bits[color]
        seen[rod] |= bit
    # A record of 7 is 1 + 2 + 4: the rod has all three colors.
    return sum(1 for record in seen if record == 7)

def max_students(seats: list[list[str]]) -> int:
    # Wrong on purpose: each row takes the most students that fit behind the row in front, leftmost pattern on a tie.
    # It never asks whether a different choice in this row would leave room for more students further back.
    m, n = len(seats), len(seats[0])
    good = [sum(1 << c for c, ch in enumerate(row) if ch == ".") for row in seats]
    patterns = [mask for mask in range(1 << n) if mask & (mask >> 1) == 0]
    prev, total = 0, 0
    for r in range(m):
        best = 0
        for mask in patterns:
            if mask & ~good[r] or prev & ((mask << 1) | (mask >> 1)):
                continue
            if bin(mask).count("1") > bin(best).count("1"):
                best = mask
        total += bin(best).count("1")
        prev = best
    return total

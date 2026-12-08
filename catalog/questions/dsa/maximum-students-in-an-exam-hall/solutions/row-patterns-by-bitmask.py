def max_students(seats: list[list[str]]) -> int:
    m, n = len(seats), len(seats[0])
    full = 1 << n
    # Bit c of good[r] is set when seat c of row r can take a student.
    good = [sum(1 << c for c, ch in enumerate(row) if ch == ".") for row in seats]
    # A row pattern is usable on its own only when no two students sit side by side.
    patterns = [mask for mask in range(full) if mask & (mask >> 1) == 0]
    # best[p] is the most students seated so far when the last row uses pattern p; -1 means unreachable.
    best = [-1] * full
    best[0] = 0
    for r in range(m):
        nxt = [-1] * full
        for cur in patterns:
            if cur & ~good[r]:
                continue
            count = bin(cur).count("1")
            # The row in front blocks the diagonal seats, which are the shifted copies of cur.
            blocked = (cur << 1) | (cur >> 1)
            for prev in patterns:
                if best[prev] < 0 or prev & blocked:
                    continue
                nxt[cur] = max(nxt[cur], best[prev] + count)
        best = nxt
    return max(best)

def max_students(seats: list[list[str]]) -> int:
    m, n = len(seats), len(seats[0])
    full = 1 << n
    # Bit c of good[r] is set when seat c of row r can take a student.
    good = [sum(1 << c for c, ch in enumerate(row) if ch == ".") for row in seats]
    # A row pattern has one bit for each student. It is usable only when no two students sit side by side:
    # move everyone one seat to the left, and nobody lands on a student.
    patterns = []
    for mask in range(full):
        moved = mask >> 1
        clash = mask & moved
        if clash == 0:
            patterns.append(mask)
    # best[p] is the most students seated so far when the last row uses pattern p; -1 means unreachable.
    best = [-1] * full
    best[0] = 0
    for r in range(m):
        nxt = [-1] * full
        for cur in patterns:
            needs_broken = cur & ~good[r]
            if needs_broken:
                continue
            count = bin(cur).count("1")
            # The seats that must stay empty in the row in front: one to each side of every student.
            blocked = (cur << 1) | (cur >> 1)
            allowed = [prev for prev in patterns if best[prev] >= 0 and (prev & blocked) == 0]
            # allowed always holds the empty pattern, so there is always a total to build on.
            ahead = max(best[prev] for prev in allowed)
            nxt[cur] = ahead + count
        best = nxt
    return max(best)

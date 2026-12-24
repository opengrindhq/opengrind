def find_rotate_steps(ring: str, key: str) -> int:
    r, m = len(ring), len(key)
    copies = {}
    for i, ch in enumerate(ring):
        copies.setdefault(ch, []).append(i)

    # cost[p]: fewest steps to spell the rest of the word when dial position p is under the pointer.
    cost = [0] * r
    for i in range(m - 1, -1, -1):
        letter = key[i]
        row = [0] * r
        for p in range(r):
            best = float("inf")
            land = -1
            for q in copies[letter]:
                gap = abs(p - q)
                turns = min(gap, r - gap)  # the shorter way round
                after = cost[q]
                total = turns + 1 + after
                if total < best:
                    best = total
                    land = q  # the copy this cost lands on
            row[p] = best
        cost = row
    return cost[0]

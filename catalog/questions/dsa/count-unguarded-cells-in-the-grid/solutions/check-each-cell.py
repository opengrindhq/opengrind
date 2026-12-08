def count_unguarded(m, n, guards, walls):
    guard_set = {(r, c) for r, c in guards}
    wall_set = {(r, c) for r, c in walls}
    count = 0
    for r in range(m):
        for c in range(n):
            if (r, c) in guard_set or (r, c) in wall_set:
                continue
            guarded = False
            for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                rr, cc = r + dr, c + dc
                while 0 <= rr < m and 0 <= cc < n and (rr, cc) not in wall_set:
                    if (rr, cc) in guard_set:
                        guarded = True
                        break
                    rr += dr
                    cc += dc
                if guarded:
                    break
            if not guarded:
                count += 1
    return count

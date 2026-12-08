def get_last_moment(n: int, left: list[int], right: list[int]) -> int:
    # Ants that meet turn around, which is the same as passing through each other: the positions are unchanged.
    ants = [(x, -1) for x in left if x > 0] + [(x, 1) for x in right if x < n]
    last = 0
    t = 0
    while ants:
        t += 1
        still_walking = []
        for x, d in ants:
            x += d
            if (d == -1 and x == 0) or (d == 1 and x == n):
                last = t
            else:
                still_walking.append((x, d))
        ants = still_walking
    return last

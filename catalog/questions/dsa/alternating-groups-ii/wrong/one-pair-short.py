def number_of_alternating_groups(colors, k):
    # Wrong on purpose: checks one neighbour pair too few, so a group that breaks on its last pair still counts.
    n = len(colors)
    count = 0
    for start in range(n):
        if all(colors[(start + t) % n] != colors[(start + t + 1) % n] for t in range(k - 2)):
            count += 1
    return count

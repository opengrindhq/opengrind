def number_of_alternating_groups(colors, k):
    # Wrong on purpose: checks one neighbour pair too few, so a group that breaks on its last pair still counts.
    n = len(colors)
    count = 0
    for start in range(n):
        alternates = True
        for t in range(k - 2):
            tile = (start + t) % n
            after = (start + t + 1) % n
            if colors[tile] == colors[after]:
                alternates = False
                break
        if alternates:
            count += 1
    return count

def number_of_alternating_groups(colors, k):
    # Wrong on purpose: treats the tiles as a line, so a group can't wrap past the last tile.
    n = len(colors)
    count = 0
    for start in range(n - k + 1):
        alternates = True
        for t in range(k - 1):
            tile = start + t
            after = start + t + 1
            if colors[tile] == colors[after]:
                alternates = False
                break
        if alternates:
            count += 1
    return count

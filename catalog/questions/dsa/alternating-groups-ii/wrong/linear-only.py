def number_of_alternating_groups(colors, k):
    # Wrong on purpose: treats the tiles as a line, so a group can't wrap past the last tile.
    count = 0
    for start in range(len(colors) - k + 1):
        if all(colors[start + t] != colors[start + t + 1] for t in range(k - 1)):
            count += 1
    return count

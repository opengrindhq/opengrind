def number_of_alternating_groups(colors):
    # Wrong on purpose: the ring is read as a line, so the first and last tiles are never checked as a middle.
    count = 0
    for i in range(1, len(colors) - 1):
        left = colors[i - 1]
        middle = colors[i]
        right = colors[i + 1]
        if middle != left and middle != right:
            count += 1
    return count

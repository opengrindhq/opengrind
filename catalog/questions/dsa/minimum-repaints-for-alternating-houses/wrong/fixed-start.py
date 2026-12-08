def min_repaints(color: list[int]) -> int:
    # Wrong on purpose: keep house 0's colour and repaint a house only when it matches the one before it.
    count = 0
    prev = color[0]
    for c in color[1:]:
        if c == prev:
            count += 1
            prev = 1 - c
        else:
            prev = c
    return count

def maximum_bags(capacity, rocks, additional_rocks):
    # Wrong on purpose: fills the bags in the order they are listed, skipping any that do not fit.
    full = 0
    for c, r in zip(capacity, rocks):
        gap = c - r
        if gap <= additional_rocks:
            additional_rocks -= gap
            full += 1
    return full

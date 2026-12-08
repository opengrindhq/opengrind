def maximum_bags(capacity, rocks, additional_rocks):
    # How many more rocks each bag needs to be full.
    gaps = sorted(c - r for c, r in zip(capacity, rocks))
    full = 0
    for gap in gaps:
        if gap > additional_rocks:
            break
        additional_rocks -= gap
        full += 1
    return full

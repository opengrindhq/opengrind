def maximum_bags(capacity, rocks, additional_rocks):
    # How many more rocks each bag needs to be full, cheapest first.
    gaps = sorted(c - r for c, r in zip(capacity, rocks))
    left = additional_rocks
    full = 0
    for gap in gaps:
        if gap > left:
            break  # every later gap is at least as big
        left -= gap
        full += 1
    return full

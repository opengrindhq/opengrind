def maximum_bags(capacity, rocks, additional_rocks):
    # Wrong on purpose: fills the bags that need the most rocks first, skipping any that do not fit.
    gaps = sorted((c - r for c, r in zip(capacity, rocks)), reverse=True)
    full = 0
    for gap in gaps:
        if gap <= additional_rocks:
            additional_rocks -= gap
            full += 1
    return full

def maximum_bags(capacity, rocks, additional_rocks):
    gaps = [c - r for c, r in zip(capacity, rocks)]
    full = 0
    while gaps:
        # Find the cheapest bag to finish by scanning all the bags that are still open.
        i = min(range(len(gaps)), key=lambda j: gaps[j])
        if gaps[i] > additional_rocks:
            break
        additional_rocks -= gaps[i]
        full += 1
        gaps.pop(i)
    return full

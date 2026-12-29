def min_cuts(cakes: int, people: int) -> int:
    # Measure each cake as `people` slices, so each person gets `cakes` slices.
    cuts = 0
    into = 0  # how many slices into a cake the last share ended
    for person in range(1, people + 1):
        into = (into + cakes) % people
        if into != 0:
            cuts += 1
    return cuts

def unique_occurrences(arr: list[int]) -> bool:
    ordered = sorted(arr)  # a sorted copy: equal values end up side by side
    counts = []
    run = 0
    for i, value in enumerate(ordered):
        run += 1
        # The run is over at the end of the copy, or when the next value differs.
        if i + 1 == len(ordered) or ordered[i + 1] != value:
            counts.append(run)
            run = 0
    return len(set(counts)) == len(counts)

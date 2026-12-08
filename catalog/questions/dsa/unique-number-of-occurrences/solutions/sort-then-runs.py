def unique_occurrences(arr: list[int]) -> bool:
    ordered = sorted(arr)
    counts = []
    run = 0
    for i, value in enumerate(ordered):
        run += 1
        if i + 1 == len(ordered) or ordered[i + 1] != value:
            counts.append(run)
            run = 0
    return len(counts) == len(set(counts))

def is_subset(arr1: list[int], arr2: list[int]) -> bool:
    # Wrong on purpose: demands the two multisets be identical.
    counts = {}
    for x in arr1:
        counts[x] = counts.get(x, 0) + 1
    for x in arr2:
        counts[x] = counts.get(x, 0) - 1
    return all(c == 0 for c in counts.values())

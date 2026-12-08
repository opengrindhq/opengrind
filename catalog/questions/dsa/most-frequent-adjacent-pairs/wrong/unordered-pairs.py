def most_frequent_adjacent_pair(arr: list[int]) -> list[int]:
    # Wrong on purpose: counts (1, 2) and (2, 1) as one unordered pair.
    counts = {}
    for i in range(len(arr) - 1):
        pair = tuple(sorted((arr[i], arr[i + 1])))
        counts[pair] = counts.get(pair, 0) + 1
    best = max(counts, key=lambda p: counts[p])
    return list(best)

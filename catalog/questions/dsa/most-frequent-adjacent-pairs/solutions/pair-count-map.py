def most_frequent_adjacent_pair(arr: list[int]) -> list[int]:
    counts = {}
    best_pair = None
    best = 0
    for i in range(len(arr) - 1):
        pair = (arr[i], arr[i + 1])
        counts[pair] = counts.get(pair, 0) + 1
        if counts[pair] > best:
            best = counts[pair]
            best_pair = pair
    return list(best_pair)

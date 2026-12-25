def minimum_abs_difference(arr: list[int]) -> list[list[int]]:
    values = sorted(arr)
    best = values[1] - values[0]
    for i in range(len(values) - 1):
        low = values[i]
        high = values[i + 1]
        gap = high - low
        best = min(best, gap)
    # A second walk, once the smallest gap is known.
    pairs = []
    for i in range(len(values) - 1):
        low = values[i]
        high = values[i + 1]
        gap = high - low
        if gap == best:
            pairs.append([low, high])
    return pairs

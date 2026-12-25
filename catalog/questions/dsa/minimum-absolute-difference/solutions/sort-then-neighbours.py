def minimum_abs_difference(arr: list[int]) -> list[list[int]]:
    values = sorted(arr)
    best = values[1] - values[0]
    for i in range(len(values) - 1):
        gap = values[i + 1] - values[i]
        best = min(best, gap)
    # A second walk, once the smallest gap is known.
    pairs = []
    for i in range(len(values) - 1):
        gap = values[i + 1] - values[i]
        if gap == best:
            pairs.append([values[i], values[i + 1]])
    return pairs

def count_copies(original: list[int], bounds: list[list[int]]) -> int:
    low, high = bounds[0]
    for i in range(1, len(original)):
        shift = original[i] - original[0]
        low = max(low, bounds[i][0] - shift)
        high = min(high, bounds[i][1] - shift)
    return max(0, high - low + 1)

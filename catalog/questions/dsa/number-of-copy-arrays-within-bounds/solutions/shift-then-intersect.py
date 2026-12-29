def count_copies(original: list[int], bounds: list[list[int]]) -> int:
    low, high = bounds[0]
    for i in range(1, len(original)):
        shift = original[i] - original[0]
        first_low = bounds[i][0] - shift
        first_high = bounds[i][1] - shift
        low = max(low, first_low)
        high = min(high, first_high)
    return max(0, high - low + 1)

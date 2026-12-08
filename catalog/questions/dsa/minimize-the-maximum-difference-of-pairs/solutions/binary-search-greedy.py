def minimize_max(nums: list[int], p: int) -> int:
    values = sorted(nums)

    def enough_pairs(limit: int) -> bool:
        # Pair each value with the next one whenever their gap fits; this makes as many pairs as possible.
        pairs = 0
        i = 0
        while i + 1 < len(values):
            if values[i + 1] - values[i] <= limit:
                pairs += 1
                i += 2
            else:
                i += 1
        return pairs >= p

    low, high = 0, values[-1] - values[0]
    while low < high:
        middle = (low + high) // 2
        if enough_pairs(middle):
            high = middle
        else:
            low = middle + 1
    return low

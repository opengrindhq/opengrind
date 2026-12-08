def minimize_max(nums: list[int], p: int) -> int:
    # Wrong on purpose: counts neighbouring pairs that fit the gap, without making sure the pairs share no value.
    values = sorted(nums)

    def enough_pairs(limit: int) -> bool:
        count = sum(1 for i in range(len(values) - 1) if values[i + 1] - values[i] <= limit)
        return count >= p

    low, high = 0, values[-1] - values[0]
    while low < high:
        middle = (low + high) // 2
        if enough_pairs(middle):
            high = middle
        else:
            low = middle + 1
    return low

def first_unique(nums: list[int]) -> int:
    counts: dict[int, int] = {}
    for value in nums:
        count = counts.get(value, 0) + 1
        counts[value] = count
    for value in nums:  # the list again, to keep its order
        count = counts[value]
        if count == 1:
            return value
    return -1

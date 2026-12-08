def divide_array(nums: list[int]) -> bool:
    # Wrong on purpose: a value only needs two or more copies to count as paired.
    counts = {}
    for x in nums:
        counts[x] = counts.get(x, 0) + 1
    return all(c >= 2 for c in counts.values())

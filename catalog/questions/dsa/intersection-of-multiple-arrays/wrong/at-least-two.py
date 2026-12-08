def intersection(nums: list[list[int]]) -> list[int]:
    # Wrong on purpose: a value counted in two lists is kept, whatever the other lists say.
    counts = [0] * 1001
    for values in nums:
        for v in values:
            counts[v] += 1
    return [v for v in range(1, 1001) if counts[v] >= 2]

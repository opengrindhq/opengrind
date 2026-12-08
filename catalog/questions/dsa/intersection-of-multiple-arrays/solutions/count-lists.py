def intersection(nums: list[list[int]]) -> list[int]:
    counts = [0] * 1001
    for values in nums:
        for v in values:
            counts[v] += 1
    # Values are distinct within a list, so a count equal to the number of lists means "in every list".
    return [v for v in range(1, 1001) if counts[v] == len(nums)]

def minimum_operations(nums: list[int]) -> int:
    # Wrong on purpose: stops at the first value that repeats when read from the left.
    seen = set()
    for i, x in enumerate(nums):
        if x in seen:
            return (i + 1 + 2) // 3
        seen.add(x)
    return 0

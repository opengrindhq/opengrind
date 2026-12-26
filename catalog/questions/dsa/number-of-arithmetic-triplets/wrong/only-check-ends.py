def arithmetic_triplets(nums: list[int], diff: int) -> int:
    seen = set(nums)
    count = 0
    for x in nums:
        third = x + 2 * diff
        if third in seen:
            count += 1
    return count

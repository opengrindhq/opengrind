def arithmetic_triplets(nums: list[int], diff: int) -> int:
    seen = set(nums)
    count = 0
    for x in nums:
        middle = x + diff
        third = x + 2 * diff
        if middle in seen and third in seen:
            count += 1
    return count

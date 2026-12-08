def count_evens(nums: list[int]) -> int:
    count = 0
    for x in nums:
        if x % 2 == 0:
            count += 1
    return count

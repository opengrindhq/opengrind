def minimum_operations(nums: list[int]) -> int:
    # Wrong on purpose: adds each number's remainder, as if a move could only go down.
    count = 0
    for x in nums:
        remainder = x % 3
        count += remainder
    return count

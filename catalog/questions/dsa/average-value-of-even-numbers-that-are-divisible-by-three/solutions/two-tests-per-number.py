def average_value(nums: list[int]) -> int:
    total = 0
    count = 0
    for n in nums:
        # Even and divisible by 3 is the same as divisible by 6.
        if n % 6 == 0:
            total += n
            count += 1
    if count == 0:
        return 0
    return total // count

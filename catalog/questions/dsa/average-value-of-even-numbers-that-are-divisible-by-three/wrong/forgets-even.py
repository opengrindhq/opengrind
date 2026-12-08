def average_value(nums: list[int]) -> int:
    # Wrong on purpose: checks divisibility by 3 only, so odd multiples of 3 are averaged too.
    total = 0
    count = 0
    for n in nums:
        if n % 3 == 0:
            total += n
            count += 1
    if count == 0:
        return 0
    return total // count

def average_value(nums: list[int]) -> int:
    # Wrong on purpose: checks divisibility by 3 only, so odd numbers such as 9 are averaged too.
    total = 0
    count = 0
    for n in nums:
        if n % 3 == 0:
            total += n
            count += 1
    if count == 0:
        return 0
    return total // count

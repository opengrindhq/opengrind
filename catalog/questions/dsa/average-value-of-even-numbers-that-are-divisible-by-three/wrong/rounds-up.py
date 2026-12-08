def average_value(nums: list[int]) -> int:
    # Wrong on purpose: rounds the average up instead of down.
    total = 0
    count = 0
    for n in nums:
        if n % 6 == 0:
            total += n
            count += 1
    if count == 0:
        return 0
    return -(-total // count)

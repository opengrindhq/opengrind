def find_numbers(nums):
    # Wrong on purpose: only the two-digit and four-digit ranges are counted.
    count = 0
    for value in nums:
        if 10 <= value <= 99 or 1000 <= value <= 9999:
            count += 1
    return count

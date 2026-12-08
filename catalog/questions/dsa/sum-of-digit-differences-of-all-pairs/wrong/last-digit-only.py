def sum_digit_differences(nums: list[int]) -> int:
    # Wrong on purpose: the units digit is compared again for every place.
    n = len(nums)
    width = len(str(nums[0]))
    total = 0
    for _ in range(width):
        counts = [0] * 10
        for x in nums:
            counts[x % 10] += 1
        same = sum(c * c for c in counts)
        total += (n * n - same) // 2
    return total

def sum_digit_differences(nums: list[int]) -> int:
    n = len(nums)
    width = len(str(nums[0]))
    total = 0
    power = 1
    for _ in range(width):
        counts = [0] * 10
        for x in nums:
            counts[x // power % 10] += 1
        # Ordered pairs that agree here; the rest of the n * n ordered pairs differ, and each pair is counted twice.
        same = sum(c * c for c in counts)
        total += (n * n - same) // 2
        power *= 10
    return total

def minimum_average_difference(nums: list[int]) -> int:
    n = len(nums)
    total_sum = sum(nums)
    left_sum = 0
    min_diff = float("inf")
    best_index = 0

    for i in range(n):
        left_sum += nums[i]
        right_sum = total_sum - left_sum

        left_avg = left_sum // (i + 1)
        right_avg = right_sum // (n - i - 1) if n - i - 1 > 0 else 0

        diff = abs(left_avg - right_avg)
        if diff < min_diff:
            min_diff = diff
            best_index = i

    return best_index

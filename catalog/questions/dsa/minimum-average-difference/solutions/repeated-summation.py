def minimum_average_difference(nums: list[int]) -> int:
    n = len(nums)
    min_diff = float("inf")
    best_index = 0

    for i in range(n):
        left_sum = sum(nums[: i + 1])
        right_sum = sum(nums[i + 1 :]) if i + 1 < n else 0

        left_avg = left_sum // (i + 1)
        right_avg = right_sum // (n - i - 1) if n - i - 1 > 0 else 0

        diff = abs(left_avg - right_avg)
        if diff < min_diff:
            min_diff = diff
            best_index = i

    return best_index

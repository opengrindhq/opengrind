def minimum_average_difference(nums: list[int]) -> int:
    n = len(nums)
    min_diff = float("inf")
    best_index = 0

    for i in range(n):
        left_count = i + 1
        right_count = n - left_count
        # Copy out each part and add it up from scratch.
        left_sum = sum(nums[:left_count])
        right_sum = sum(nums[left_count:])

        left_avg = left_sum // left_count
        # The average of no numbers is 0.
        right_avg = right_sum // right_count if right_count > 0 else 0

        diff = abs(left_avg - right_avg)
        if diff < min_diff:
            min_diff = diff
            best_index = i

    return best_index

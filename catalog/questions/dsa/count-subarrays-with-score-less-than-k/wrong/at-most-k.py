def count_subarrays(nums: list[int], k: int) -> int:
    # Wrong on purpose: counts runs scoring at most k, so a run that scores exactly k slips in.
    total = 0
    left = 0
    run_sum = 0
    for right, value in enumerate(nums):
        run_sum += value
        while run_sum * (right - left + 1) > k:
            run_sum -= nums[left]
            left += 1
        total += right - left + 1
    return total

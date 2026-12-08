def count_subarrays(nums: list[int], k: int) -> int:
    total = 0
    left = 0
    run_sum = 0
    for right, value in enumerate(nums):
        run_sum += value
        # Every run that starts at `left` and ends at `right` is too high: move the start inward.
        while run_sum * (right - left + 1) >= k:
            run_sum -= nums[left]
            left += 1
        # Every start from `left` to `right` gives a run scoring below k.
        total += right - left + 1
    return total

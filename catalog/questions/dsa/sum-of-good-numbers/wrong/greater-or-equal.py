def sum_of_good_numbers(nums: list[int], k: int) -> int:
    # Wrong on purpose: an element that only ties with a neighbour is counted as good.
    n = len(nums)
    total = 0
    for i in range(n):
        before_ok = i - k < 0 or nums[i] >= nums[i - k]
        after_ok = i + k >= n or nums[i] >= nums[i + k]
        if before_ok and after_ok:
            total += nums[i]
    return total

def sum_of_good_numbers(nums: list[int], k: int) -> int:
    # Wrong on purpose: an element that only ties with one k places away is counted as good.
    n = len(nums)
    total = 0
    for i in range(n):
        before = i - k
        after = i + k
        before_ok = before < 0 or nums[i] >= nums[before]
        after_ok = after >= n or nums[i] >= nums[after]
        if before_ok and after_ok:
            total += nums[i]
    return total

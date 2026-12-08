def max_ascending_sum(nums: list[int]) -> int:
    # Wrong on purpose: returns the total of the longest rising stretch, not the largest total.
    best_len, best_sum = 0, 0
    run_len, run_sum = 0, 0
    for i in range(len(nums)):
        if i > 0 and nums[i] > nums[i - 1]:
            run_len += 1
            run_sum += nums[i]
        else:
            run_len, run_sum = 1, nums[i]
        if run_len > best_len:
            best_len, best_sum = run_len, run_sum
    return best_sum

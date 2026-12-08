def count_subarrays(nums: list[int], k: int) -> int:
    total = 0
    for start in range(len(nums)):
        run_sum = 0
        for end in range(start, len(nums)):
            run_sum += nums[end]
            if run_sum * (end - start + 1) < k:
                total += 1
    return total

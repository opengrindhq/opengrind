def count_subarrays(nums: list[int], k: int) -> int:
    total = 0
    for start in range(len(nums)):
        run_sum = 0
        for end in range(start, len(nums)):
            run_sum += nums[end]
            length = end - start + 1
            score = run_sum * length
            if score < k:
                total += 1
    return total

def longest_arith_seq_length(nums: list[int]) -> int:
    n = len(nums)
    best = 2
    for i in range(n):
        for j in range(i + 1, n):
            step = nums[j] - nums[i]
            # Walk forward, taking the first later number that continues the run.
            target = nums[j] + step
            length = 2
            for k in range(j + 1, n):
                if nums[k] == target:
                    length += 1
                    target += step
            best = max(best, length)
    return best

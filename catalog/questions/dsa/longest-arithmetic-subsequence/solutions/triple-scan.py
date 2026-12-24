def longest_arith_seq_length(nums: list[int]) -> int:
    n = len(nums)
    best = 2  # any two numbers form a run
    for i in range(n - 1):
        for j in range(i + 1, n):
            step = nums[j] - nums[i]
            # Walk forward, taking the first later number that continues the run.
            last = j  # position of the last number taken
            target = nums[last] + step
            length = 2
            for k in range(j + 1, n):
                if nums[k] == target:
                    last = k
                    target = nums[last] + step
                    length += 1
            best = max(best, length)
    return best

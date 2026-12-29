def count_quadruplets(nums: list[int]) -> int:
    pair_sums = {}
    total = 0
    for c in range(len(nums)):
        if c >= 2:
            # Add the pairs that end just before c, so every pair before c is in the tally once.
            b = c - 1
            for a in range(b):
                s = nums[a] + nums[b]
                pair_sums[s] = pair_sums.get(s, 0) + 1
        for d in range(c + 1, len(nums)):
            need = nums[d] - nums[c]
            found = pair_sums.get(need, 0)
            total += found
    return total

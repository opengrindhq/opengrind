def length_of_lis(nums: list[int]) -> int:
    # best[i] is the longest rising run that ends at nums[i]. Alone, a value is a run of 1.
    best = [1] * len(nums)
    for i in range(len(nums)):
        for j in range(i):
            # Only an earlier, strictly smaller value can come just before nums[i].
            if nums[j] < nums[i]:
                best[i] = max(best[i], best[j] + 1)
    return max(best)

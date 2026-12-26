def maximum_subarray_sum(nums: list[int], k: int) -> int:
    best = None
    for i in range(len(nums)):
        total = 0
        for j in range(i, len(nums)):
            total += nums[j]  # the sum of the run from i to j
            gap = abs(nums[i] - nums[j])
            if gap == k and (best is None or total > best):
                best = total
    return 0 if best is None else best

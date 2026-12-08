def kth_largest_subarray_sum(nums: list[int], k: int) -> int:
    # Wrong on purpose: repeated sums are merged, so they lose their own places.
    sums = set()
    n = len(nums)
    for start in range(n):
        total = 0
        for end in range(start, n):
            total += nums[end]
            sums.add(total)
    ordered = sorted(sums)
    return ordered[len(ordered) - k]

def get_largest_outlier(nums: list[int]) -> int:
    total = sum(nums)
    n = len(nums)
    best = None
    for a in range(n):
        for b in range(n):
            if a == b:
                continue
            # The sum element is nums[a], the outlier is nums[b], and everything else must add up to nums[a].
            rest = total - nums[a] - nums[b]
            if rest == nums[a]:
                if best is None or nums[b] > best:
                    best = nums[b]
    return best

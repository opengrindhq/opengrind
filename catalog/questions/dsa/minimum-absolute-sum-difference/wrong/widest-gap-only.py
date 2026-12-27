MOD = 10**9 + 7


def min_absolute_sum_diff(nums1: list[int], nums2: list[int]) -> int:
    # Wrong on purpose: only the position with the widest gap is ever fixed.
    gaps = [abs(value - target) for value, target in zip(nums1, nums2)]
    widest = gaps.index(max(gaps))
    nearest = min(abs(copy - nums2[widest]) for copy in nums1)
    return (sum(gaps) - gaps[widest] + nearest) % MOD

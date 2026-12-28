MOD = 10**9 + 7


def min_absolute_sum_diff(nums1: list[int], nums2: list[int]) -> int:
    total = 0
    best_saving = 0
    for value, target in zip(nums1, nums2):
        gap = abs(value - target)
        total += gap
        # The value already here is one of the copies, so nearest never ends above gap.
        nearest = float("inf")
        for copy in nums1:
            new_gap = abs(copy - target)
            nearest = min(nearest, new_gap)
        saving = gap - nearest
        best_saving = max(best_saving, saving)
    return (total - best_saving) % MOD

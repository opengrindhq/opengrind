def max_score_after_splice(nums1: list[int], nums2: list[int]) -> int:
    # Wrong on purpose: only looks for a stretch that lifts nums1's sum, and never one that lifts nums2's.
    total1, total2 = sum(nums1), sum(nums2)
    gain = run = 0
    for a, b in zip(nums1, nums2):
        run = max(0, run + b - a)
        gain = max(gain, run)
    return max(total1 + gain, total2)

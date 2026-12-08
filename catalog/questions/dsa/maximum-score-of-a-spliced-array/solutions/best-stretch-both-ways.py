def max_score_after_splice(nums1: list[int], nums2: list[int]) -> int:
    total1, total2 = sum(nums1), sum(nums2)
    # run1 is the best total of nums2 - nums1 over a stretch ending here; 0 means the stretch starts over.
    # run2 is the same with the two arrays swapped roles.
    gain1 = gain2 = run1 = run2 = 0
    for a, b in zip(nums1, nums2):
        run1 = max(0, run1 + b - a)
        run2 = max(0, run2 + a - b)
        gain1 = max(gain1, run1)
        gain2 = max(gain2, run2)
    return max(total1 + gain1, total2 + gain2)

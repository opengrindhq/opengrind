def max_non_decreasing_length(nums1: list[int], nums2: list[int]) -> int:
    # Wrong on purpose: one run, always extended with the smaller value that fits; restarts only when stuck.
    best = run = 1
    last = min(nums1[0], nums2[0])
    for i in range(1, len(nums1)):
        fits = [v for v in (nums1[i], nums2[i]) if v >= last]
        if fits:
            run += 1
            last = min(fits)
        else:
            run = 1
            last = min(nums1[i], nums2[i])
        best = max(best, run)
    return best

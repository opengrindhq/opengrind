def find_median_sorted_arrays(nums1, nums2):
    # Search the cut in the shorter list; the cut in the longer list follows from it.
    if len(nums1) > len(nums2):
        nums1, nums2 = nums2, nums1
    m, n = len(nums1), len(nums2)
    half = (m + n + 1) // 2
    lo, hi = 0, m
    while True:
        i = (lo + hi) // 2
        j = half - i
        left1 = nums1[i - 1] if i > 0 else float("-inf")
        right1 = nums1[i] if i < m else float("inf")
        left2 = nums2[j - 1] if j > 0 else float("-inf")
        right2 = nums2[j] if j < n else float("inf")
        if left1 <= right2 and left2 <= right1:
            left_max = max(left1, left2)
            if (m + n) % 2 == 1:
                return float(left_max)
            right_min = min(right1, right2)
            return (left_max + right_min) / 2
        if left1 > right2:
            hi = i - 1
        else:
            lo = i + 1

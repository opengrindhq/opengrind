def get_common(nums1: list[int], nums2: list[int]) -> int:
    best = -1
    for a in nums1:
        for b in nums2:
            if a == b and (best == -1 or a < best):
                best = a
    return best

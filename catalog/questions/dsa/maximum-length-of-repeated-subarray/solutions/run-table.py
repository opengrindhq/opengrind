def find_length(nums1: list[int], nums2: list[int]) -> int:
    best = 0
    prev = [0] * (len(nums2) + 1)  # prev[j]: run length ending at the previous nums1 value and nums2[j - 1]
    for a in nums1:
        cur = [0] * (len(nums2) + 1)
        for j, b in enumerate(nums2, 1):
            if a == b:
                cur[j] = prev[j - 1] + 1
                best = max(best, cur[j])
        prev = cur
    return best

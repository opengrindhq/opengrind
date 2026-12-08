def find_length(nums1: list[int], nums2: list[int]) -> int:
    best = 0
    m = len(nums2)
    prev = [0] * (m + 1)
    for a in nums1:
        cur = [0] * (m + 1)
        for j in range(1, m + 1):
            if a == nums2[j - 1]:
                cur[j] = prev[j - 1] + 1
            else:
                cur[j] = prev[j - 1]
            best = max(best, cur[j])
        prev = cur
    return best

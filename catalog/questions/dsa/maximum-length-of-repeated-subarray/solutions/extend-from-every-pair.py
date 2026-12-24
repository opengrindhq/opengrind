def find_length(nums1: list[int], nums2: list[int]) -> int:
    n, m = len(nums1), len(nums2)
    best = 0
    for i in range(n):
        for j in range(m):
            k = 0  # values matched side by side from i and j
            while i + k < n and j + k < m and nums1[i + k] == nums2[j + k]:
                k += 1
            best = max(best, k)
    return best

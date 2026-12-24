def find_length(nums1: list[int], nums2: list[int]) -> int:
    n, m = len(nums1), len(nums2)
    best = 0
    # prev[j]: the length of the shared run ending at value i - 1 of nums1 and value j of nums2, counted from 1.
    prev = [0] * (m + 1)
    for i in range(1, n + 1):
        a = nums1[i - 1]
        cur = [0] * (m + 1)
        for j in range(1, m + 1):
            b = nums2[j - 1]
            before = prev[j - 1]  # the run ending one position earlier in both arrays
            if a == b:
                cur[j] = before + 1
                best = max(best, cur[j])
            # Otherwise cur[j] stays 0: no shared run ends at two different values.
        prev = cur
    return best

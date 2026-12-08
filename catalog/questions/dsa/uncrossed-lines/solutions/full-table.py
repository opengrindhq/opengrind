def max_uncrossed_lines(nums1: list[int], nums2: list[int]) -> int:
    m = len(nums2)
    # best[j] is the answer for the top numbers read so far and the first j bottom numbers.
    best = [0] * (m + 1)
    for x in nums1:
        diag = 0  # the previous answer for one fewer bottom number, from the row above
        for j in range(1, m + 1):
            above = best[j]
            if x == nums2[j - 1]:
                best[j] = diag + 1
            else:
                best[j] = max(above, best[j - 1])
            diag = above
    return best[m]

def max_uncrossed_lines(nums1: list[int], nums2: list[int]) -> int:
    n, m = len(nums1), len(nums2)
    # best[j] is the answer for the top numbers read so far and the first j bottom numbers.
    best = [0] * (m + 1)
    for i in range(1, n + 1):
        x = nums1[i - 1]
        next_diag = 0  # an empty bottom row allows no lines
        for j in range(1, m + 1):
            y = nums2[j - 1]
            # up and diag are from the row above, left is from this row.
            diag, up, left = next_diag, best[j], best[j - 1]
            next_diag = up  # best[j] is about to be overwritten
            if x == y:
                # Join the last two numbers.
                best[j] = diag + 1
            else:
                # Lines from both x and y would cross: leave out x (up) or y (left).
                best[j] = max(up, left)
    return best[m]

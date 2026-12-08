def good_triplets(nums1, nums2):
    n = len(nums1)
    pos2 = [0] * n
    for i, v in enumerate(nums2):
        pos2[v] = i
    tree = [0] * (n + 1)
    total = 0
    for i, v in enumerate(nums1):
        p = pos2[v]
        # Earlier values in nums1 that also sit before p in nums2.
        left, j = 0, p
        while j > 0:
            left += tree[j]
            j -= j & -j
        # Values after v in nums2 are either after v in nums1 too (right) or were already placed (left).
        right = (n - 1 - p) - (i - left)
        total += left * right
        j = p + 1
        while j <= n:
            tree[j] += 1
            j += j & -j
    return total

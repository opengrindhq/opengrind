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
        # Of the i values already passed, left sit before p, so the rest sit after it. The other
        # places after p hold values that come later in nums1 too.
        places_after = n - 1 - p
        passed_after = i - left
        right = places_after - passed_after
        total += left * right
        # Mark place p as passed. The tree counts from slot 1, so place p is slot p + 1.
        j = p + 1
        while j <= n:
            tree[j] += 1
            j += j & -j
    return total

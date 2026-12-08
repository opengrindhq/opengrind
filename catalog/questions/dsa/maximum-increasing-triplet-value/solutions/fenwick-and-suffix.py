def maximum_increasing_triplet_value(nums: list[int]) -> int:
    n = len(nums)
    NEG = -(1 << 62)
    values = sorted(set(nums))
    rank = {v: i + 1 for i, v in enumerate(values)}
    m = len(values)
    # Fenwick tree over value ranks; a prefix query gives the largest earlier value below nums[j].
    tree = [NEG] * (m + 1)
    # suffix[k] is the largest value at index k or later.
    suffix = [NEG] * (n + 1)
    for k in range(n - 1, -1, -1):
        suffix[k] = max(suffix[k + 1], nums[k])
    best = NEG
    for j in range(n):
        r = rank[nums[j]]
        left = NEG
        p = r - 1
        while p > 0:
            left = max(left, tree[p])
            p -= p & -p
        right = suffix[j + 1]
        if left != NEG and right > nums[j]:
            best = max(best, left - nums[j] + right)
        p = r
        while p <= m:
            tree[p] = max(tree[p], nums[j])
            p += p & -p
    return best

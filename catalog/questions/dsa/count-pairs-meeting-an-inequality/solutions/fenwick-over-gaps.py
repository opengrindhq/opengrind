def number_of_pairs(nums1, nums2, diff):
    # Each position's value is nums1 minus nums2, and every value lies in [-20000, 20000].
    offset = 20001
    size = 40001
    tree = [0] * (size + 1)
    count = 0
    for a, b in zip(nums1, nums2):
        gap = a - b
        # Earlier values g with g <= gap + diff. The bound is capped at the top of the value range.
        bound = min(gap + diff, 20000)
        if bound >= -20000:
            i = bound + offset
            while i > 0:
                count += tree[i]
                i -= i & -i
        i = gap + offset
        while i <= size:
            tree[i] += 1
            i += i & -i
    return count

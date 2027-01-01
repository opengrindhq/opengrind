def number_of_pairs(nums1, nums2, diff):
    # Every gap lies in [-20000, 20000], so the offset puts them on positions 1 to 40001.
    offset = 20001
    size = 40001
    tree = [0] * (size + 1)
    count = 0
    for a, b in zip(nums1, nums2):
        gap = a - b
        # Earlier gaps that are at most gap + diff. The bound is capped at the largest possible gap.
        bound = min(gap + diff, 20000)
        if bound >= -20000:
            block = bound + offset
            while block > 0:
                count += tree[block]
                block -= block & -block
        block = gap + offset
        while block <= size:
            tree[block] += 1
            block += block & -block
    return count

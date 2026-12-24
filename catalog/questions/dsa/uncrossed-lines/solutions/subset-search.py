def max_uncrossed_lines(nums1: list[int], nums2: list[int]) -> int:
    n = len(nums1)
    best = 0
    # Each bit of mask says whether that top number is picked.
    for mask in range(1 << n):
        picked = [nums1[i] for i in range(n) if mask >> i & 1]
        # Only a longer choice can beat best, so a shorter one is not checked.
        if len(picked) <= best:
            continue
        # Walk the bottom row once, joining the picked numbers in order.
        joined = 0
        for y in nums2:
            if joined < len(picked) and picked[joined] == y:
                joined += 1
        if joined == len(picked):
            best = joined
    return best

def max_non_decreasing_length(nums1: list[int], nums2: list[int]) -> int:
    # Longest run ending at the current position on the value from nums1, and on the value from nums2.
    ending1 = ending2 = 1
    best = 1
    for i in range(1, len(nums1)):
        before1, before2 = nums1[i - 1], nums2[i - 1]
        lengths = []
        for value in (nums1[i], nums2[i]):
            # A value above this one can't come before it, so it passes on no run.
            from1 = ending1 if before1 <= value else 0
            from2 = ending2 if before2 <= value else 0
            earlier = max(from1, from2)
            length = earlier + 1
            best = max(best, length)
            lengths.append(length)
        # Only now: both new lengths needed both old ones.
        ending1, ending2 = lengths
    return best

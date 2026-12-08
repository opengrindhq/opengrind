def max_uncrossed_lines(nums1: list[int], nums2: list[int]) -> int:
    count = 0
    start = 0
    for x in nums1:
        # Mistake: join each number to the first equal number still ahead, and never skip one.
        k = start
        while k < len(nums2) and nums2[k] != x:
            k += 1
        if k < len(nums2):
            count += 1
            start = k + 1
    return count

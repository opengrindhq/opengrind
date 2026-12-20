def length_of_lis(nums: list[int]) -> int:
    # ends[k] is the smallest value that can end a rising run of length k + 1.
    ends: list[int] = []
    for x in nums:
        # Binary search for the first end that is not smaller than x.
        lo, hi = 0, len(ends)
        while lo < hi:
            mid = (lo + hi) // 2
            if ends[mid] < x:
                lo = mid + 1
            else:
                hi = mid
        if lo == len(ends):
            ends.append(x)
        else:
            ends[lo] = x
    return len(ends)

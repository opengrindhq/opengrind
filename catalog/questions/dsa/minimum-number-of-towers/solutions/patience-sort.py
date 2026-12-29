def min_towers(arr: list[int]) -> int:
    # tops[i] is the top cube of tower i. The tops never go down from left to right.
    tops: list[int] = []
    for cube in arr:
        # Binary search for the first top that is larger than the cube.
        lo, hi = 0, len(tops)
        while lo < hi:
            mid = (lo + hi) // 2
            if tops[mid] <= cube:
                lo = mid + 1
            else:
                hi = mid
        if lo == len(tops):
            tops.append(cube)
        else:
            tops[lo] = cube
    return len(tops)

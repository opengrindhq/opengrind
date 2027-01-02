def max_prefix_mex_sum(arr: list[int]) -> int:
    # Wrong on purpose: sort the array, then add up the MEX of each prefix of the sorted array.
    order = sorted(arr)
    total = 0
    seen = set()
    mex = 0
    for v in order:
        seen.add(v)
        while mex in seen:
            mex += 1
        total += mex
    return total

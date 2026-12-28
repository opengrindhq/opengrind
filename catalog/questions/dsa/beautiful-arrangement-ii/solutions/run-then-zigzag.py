def construct_array(n: int, k: int) -> list[int]:
    # The numbers below the block climb in order. Their gaps are all 1, which the block gives anyway.
    ans = list(range(1, n - k))
    # The last k + 1 numbers alternate between the lowest and highest left, so their gaps are k down to 1.
    lo, hi, remaining = n - k, n, k + 1
    take_low = True
    while remaining > 0:
        if take_low:
            ans.append(lo)
            lo += 1
        else:
            ans.append(hi)
            hi -= 1
        remaining -= 1
        take_low = not take_low
    return ans

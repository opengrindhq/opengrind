def construct_array(n: int, k: int) -> list[int]:
    # Wrong on purpose: the alternating block holds k numbers, not k + 1, so only k - 1 gap sizes appear.
    ans = list(range(1, n - k + 1))
    lo, hi, remaining = n - k + 1, n, k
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

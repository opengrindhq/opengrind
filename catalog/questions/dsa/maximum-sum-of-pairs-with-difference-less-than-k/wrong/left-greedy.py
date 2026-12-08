def max_close_pair_sum(arr: list[int], k: int) -> int:
    # Wrong on purpose: take the first close pair found from the smallest value, and skip both.
    s = sorted(arr)
    total = 0
    i = 0
    while i + 1 < len(s):
        if s[i + 1] - s[i] < k:
            total += s[i] + s[i + 1]
            i += 2
        else:
            i += 1
    return total

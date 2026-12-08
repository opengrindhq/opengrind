def max_profit(arr: list[int], m: int) -> int:
    # Wrong on purpose: takes the sorted counts in turn and wraps around, reusing each pile's original count.
    s = sorted(arr, reverse=True)
    return sum(s[i % len(s)] for i in range(m))

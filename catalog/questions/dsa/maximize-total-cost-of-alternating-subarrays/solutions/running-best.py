def maximum_total_cost(nums: list[int]) -> int:
    best_even = 0          # best head start among the even cuts
    best_odd = -10 ** 30   # no odd cut yet
    alt = 0                # running sum with signs + - + - from index 0
    best = 0
    for i, x in enumerate(nums):
        alt += x if i % 2 == 0 else -x
        from_even = alt + best_even
        from_odd = best_odd - alt
        best = max(from_even, from_odd)
        cut = i + 1
        if cut % 2 == 0:
            head_start = best - alt
            best_even = max(best_even, head_start)
        else:
            head_start = best + alt
            best_odd = max(best_odd, head_start)
    return best

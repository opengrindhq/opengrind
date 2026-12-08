def maximum_total_cost(nums: list[int]) -> int:
    best_even = 0
    best_odd = -10 ** 30
    alt = 0
    best = 0
    for i, x in enumerate(nums):
        alt_next = alt + (x if i % 2 == 0 else -x)
        best = max(alt_next + best_even, best_odd - alt_next)
        j = i + 1
        if j % 2 == 0:
            best_even = max(best_even, best - alt_next)
        else:
            best_odd = max(best_odd, best + alt_next)
        alt = alt_next
    return best

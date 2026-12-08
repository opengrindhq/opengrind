def max_sum_div_three(nums: list[int]) -> int:
    # Wrong on purpose: every remainder record starts at zero, as if an empty choice reached each remainder.
    best = [0, 0, 0]
    for x in nums:
        nxt = best[:]
        for r in range(3):
            t = (r + x) % 3
            nxt[t] = max(nxt[t], best[r] + x)
        best = nxt
    return best[0]

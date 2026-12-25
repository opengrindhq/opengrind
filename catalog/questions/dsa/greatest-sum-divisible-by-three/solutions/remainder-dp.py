def max_sum_div_three(nums: list[int]) -> int:
    # best[r]: the largest sum so far that leaves remainder r (neg if there is none yet).
    neg = float("-inf")
    best = [0, neg, neg]
    for x in nums:
        # Read from a copy, so x is added at most once.
        before = best[:]
        for r in range(3):
            if before[r] != neg:
                total = before[r] + x
                t = (r + x) % 3
                held = best[t]
                best[t] = max(held, total)
    return best[0]

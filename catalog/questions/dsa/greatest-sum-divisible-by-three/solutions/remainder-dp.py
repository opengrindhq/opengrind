def max_sum_div_three(nums: list[int]) -> int:
    # best[r]: the largest sum of a chosen set whose remainder mod 3 is r (-inf if there is none yet).
    neg = float("-inf")
    best = [0, neg, neg]
    for x in nums:
        nxt = best[:]
        for r in range(3):
            if best[r] != neg:
                t = (r + x) % 3
                nxt[t] = max(nxt[t], best[r] + x)
        best = nxt
    return best[0]

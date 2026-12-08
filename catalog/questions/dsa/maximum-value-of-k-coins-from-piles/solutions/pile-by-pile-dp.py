def max_value_of_coins(piles: list[list[int]], k: int) -> int:
    # best[j]: the most value from the stacks seen so far, taking at most j coins
    best = [0] * (k + 1)
    for pile in piles:
        # Prefix sums: prefix[t] is the value of the top t coins. Only k coins can ever be taken.
        prefix = [0]
        for coin in pile[:k]:
            prefix.append(prefix[-1] + coin)
        nxt = best[:]
        for j in range(1, k + 1):
            for t in range(1, min(len(prefix) - 1, j) + 1):
                nxt[j] = max(nxt[j], best[j - t] + prefix[t])
        best = nxt
    return best[k]

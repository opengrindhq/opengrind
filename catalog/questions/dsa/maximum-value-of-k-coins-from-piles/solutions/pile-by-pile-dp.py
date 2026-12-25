def max_value_of_coins(piles: list[list[int]], k: int) -> int:
    # best[j]: the most value from the piles seen so far, taking at most j coins
    best = [0] * (k + 1)
    for pile in piles:
        # prefix[t] is the value of the top t coins. Only k coins can ever be taken.
        prefix = [0]
        for coin in pile[:k]:
            prefix.append(prefix[-1] + coin)
        prev = best
        best = prev[:]  # taking none of this pile
        for j in range(1, k + 1):
            for t in range(1, min(len(prefix) - 1, j) + 1):
                rest = j - t  # coins left for the piles before
                total = prev[rest] + prefix[t]
                best[j] = max(best[j], total)
    return best[k]

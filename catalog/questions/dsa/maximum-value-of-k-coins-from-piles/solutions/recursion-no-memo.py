def max_value_of_coins(piles: list[list[int]], k: int) -> int:
    def best_from(i: int, left: int) -> int:
        # Best total from piles i onward, taking at most `left` coins.
        if left == 0:
            return 0
        fits = min(len(piles[i]), left)  # the most coins this pile can give
        best = 0
        total = 0  # value of this pile's top t coins
        for t in range(fits + 1):
            if t > 0:
                total += piles[i][t - 1]
            after = best_from(i + 1, left - t) if i + 1 < len(piles) else 0
            best = max(best, total + after)
        return best

    result = best_from(0, k)
    return result

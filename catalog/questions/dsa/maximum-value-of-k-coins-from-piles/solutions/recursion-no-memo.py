def max_value_of_coins(piles: list[list[int]], k: int) -> int:
    def best_from(i: int, left: int) -> int:
        # Best total from stacks i onward, taking at most `left` coins.
        if left == 0 or i == len(piles):
            return 0
        best = 0
        total = 0
        for t in range(0, min(len(piles[i]), left) + 1):
            if t:
                total += piles[i][t - 1]  # the t-th coin from the top
            best = max(best, total + best_from(i + 1, left - t))
        return best

    return best_from(0, k)

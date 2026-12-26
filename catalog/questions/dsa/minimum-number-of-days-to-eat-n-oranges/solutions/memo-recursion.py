def min_days(n: int) -> int:
    # Every pile reached from n is n divided by some product of 2s and 3s, rounded down: a few hundred at most.
    memo = {0: 0, 1: 1}

    def days(pile):
        if pile in memo:
            return memo[pile]
        best = pile  # one orange a day always works
        for parts in (2, 3):
            extra = pile % parts    # eaten one a day, so the rest splits evenly
            kept = pile // parts    # what the bite leaves: a half or a third
            after = days(kept)
            total = extra + 1 + after
            best = min(best, total)
        memo[pile] = best
        return best

    result = days(n)
    return result

def min_days(n: int) -> int:
    # Wrong on purpose: only eating one orange or halving is ever considered, never the two-thirds bite.
    memo = {0: 0, 1: 1}

    def days(pile: int) -> int:
        if pile not in memo:
            best = 1 + days(pile - 1)
            if pile % 2 == 0:
                best = min(best, 1 + days(pile // 2))
            memo[pile] = best
        return memo[pile]

    return days(n)

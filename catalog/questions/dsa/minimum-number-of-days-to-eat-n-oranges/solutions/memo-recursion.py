def min_days(n: int) -> int:
    # Every pile reached from n is n divided by some product of 2s and 3s, so only a few hundred are ever solved.
    memo = {0: 0, 1: 1}

    def days(pile: int) -> int:
        if pile not in memo:
            # Eat the leftover oranges one at a time, then take the half or the two thirds, and count that day.
            memo[pile] = 1 + min(pile % 2 + days(pile // 2), pile % 3 + days(pile // 3))
        return memo[pile]

    return days(n)

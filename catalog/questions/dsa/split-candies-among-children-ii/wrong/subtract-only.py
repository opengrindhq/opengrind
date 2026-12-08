def distribute_candies(n: int, limit: int) -> int:
    # Wrong on purpose: takes away the splits where one child is over the limit, but never adds back
    # the splits where two children are over it at once.
    def ways(total: int) -> int:
        return (total + 2) * (total + 1) // 2 if total >= 0 else 0

    over = limit + 1
    return ways(n) - 3 * ways(n - over)

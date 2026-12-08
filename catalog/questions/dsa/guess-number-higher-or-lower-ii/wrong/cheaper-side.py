def get_money_amount(n: int) -> int:
    # Wrong on purpose: the cheaper side is assumed after each wrong guess.
    memo: dict[tuple[int, int], int] = {}

    def cost(lo: int, hi: int) -> int:
        if lo >= hi:
            return 0
        if (lo, hi) not in memo:
            memo[(lo, hi)] = min(x + min(cost(lo, x - 1), cost(x + 1, hi)) for x in range(lo, hi + 1))
        return memo[(lo, hi)]

    return cost(1, n)

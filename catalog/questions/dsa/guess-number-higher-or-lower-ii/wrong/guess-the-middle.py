def get_money_amount(n: int) -> int:
    # Wrong on purpose: the guess is always the middle of the range.
    def cost(lo: int, hi: int) -> int:
        if lo >= hi:
            return 0
        mid = (lo + hi) // 2
        return mid + max(cost(lo, mid - 1), cost(mid + 1, hi))

    return cost(1, n)

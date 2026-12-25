def get_money_amount(n: int) -> int:
    # Wrong on purpose: the guess is always the middle of the range.
    def cost(lo: int, hi: int) -> int:
        if lo == hi:
            return 0
        mid = (lo + hi) // 2
        below = cost(lo, mid - 1) if mid > lo else 0
        above = cost(mid + 1, hi) if mid < hi else 0
        worst = mid + max(below, above)
        return worst

    return cost(1, n)

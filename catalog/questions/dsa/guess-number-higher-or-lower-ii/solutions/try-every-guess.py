def get_money_amount(n: int) -> int:
    def cost(lo: int, hi: int) -> int:
        if lo >= hi:
            return 0
        best = None
        for x in range(lo, hi + 1):
            worst = x + max(cost(lo, x - 1), cost(x + 1, hi))
            if best is None or worst < best:
                best = worst
        return best

    return cost(1, n)

def get_money_amount(n: int) -> int:
    def cost(lo: int, hi: int) -> int:
        if lo == hi:
            return 0  # one number left: the guess is right, and free
        cheapest = None
        for x in range(lo, hi + 1):
            below = cost(lo, x - 1) if x > lo else 0
            above = cost(x + 1, hi) if x < hi else 0
            worst = x + max(below, above)  # the number may be on the dearer side
            if cheapest is None or worst < cheapest:
                cheapest = worst
        return cheapest

    return cost(1, n)

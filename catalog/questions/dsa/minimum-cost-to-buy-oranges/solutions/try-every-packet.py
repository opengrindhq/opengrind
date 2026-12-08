def min_orange_cost(cost: list[int], w: int) -> int:
    def cheapest_for(left: int) -> int:
        if left == 0:
            return 0
        best = -1
        for i, price in enumerate(cost):
            size = i + 1
            if price == -1 or size > left:
                continue
            rest = cheapest_for(left - size)
            if rest == -1:
                continue
            total = rest + price
            if best == -1 or total < best:
                best = total
        return best
    return cheapest_for(w)

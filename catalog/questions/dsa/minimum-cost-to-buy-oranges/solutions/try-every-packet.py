def min_orange_cost(cost: list[int], w: int) -> int:
    def cheapest_for(left: int) -> int:
        # The lowest price for exactly `left` kg, or -1 if it can't be bought.
        if left == 0:
            return 0
        best = -1
        for i, price in enumerate(cost):
            size = i + 1
            if price == -1 or size > left:
                continue
            rest = left - size  # the kg still to buy after this packet
            rest_price = cheapest_for(rest)
            if rest_price == -1:
                continue
            total = rest_price + price
            if best == -1 or total < best:
                best = total
        return best

    result = cheapest_for(w)
    return result

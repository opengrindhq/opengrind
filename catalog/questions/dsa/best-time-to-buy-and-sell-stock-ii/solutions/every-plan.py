def max_profit(prices: list[int]) -> int:
    def best(day: int, holding: bool) -> int:
        # The most money the days from `day` on can add, given whether we hold a share.
        if day == len(prices):
            return 0  # an unsold share is worth nothing now
        price = prices[day]
        move = "wait"
        waited = best(day + 1, holding)
        if holding:
            move = "sell"
            after = best(day + 1, False)
            moved = after + price
        else:
            move = "buy"
            after = best(day + 1, True)
            moved = after - price
        answer = max(waited, moved)
        return answer

    total = best(0, False)
    return total

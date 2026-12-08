def max_profit(prices: list[int]) -> int:
    def best(day: int, holding: bool) -> int:
        if day == len(prices):
            return 0
        options = [best(day + 1, holding)]
        if holding:
            options.append(prices[day] + best(day + 1, False))
        else:
            options.append(-prices[day] + best(day + 1, True))
        return max(options)

    return best(0, False)

def get_descent_periods(prices: list[int]) -> int:
    # Wrong on purpose: any fall extends the run, not only a fall of exactly one.
    total = 0
    run = 0
    for i, price in enumerate(prices):
        if i > 0 and prices[i - 1] > price:
            run += 1
        else:
            run = 1
        total += run
    return total

def get_descent_periods(prices: list[int]) -> int:
    total = 0
    for i in range(len(prices)):
        j = i + 1
        while j < len(prices) and prices[j - 1] - prices[j] == 1:
            j += 1
        found = j - i
        total += found
    return total

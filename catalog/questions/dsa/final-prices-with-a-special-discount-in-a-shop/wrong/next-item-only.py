def final_prices(prices: list[int]) -> list[int]:
    # Wrong on purpose: only the very next item can give a discount.
    answer = list(prices)
    for i in range(len(prices) - 1):
        if prices[i + 1] <= prices[i]:
            answer[i] -= prices[i + 1]
    return answer

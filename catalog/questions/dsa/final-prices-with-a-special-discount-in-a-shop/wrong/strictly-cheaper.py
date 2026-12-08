def final_prices(prices: list[int]) -> list[int]:
    # Wrong on purpose: an equal price never counts as a discount.
    answer = []
    for i, p in enumerate(prices):
        discount = 0
        for j in range(i + 1, len(prices)):
            if prices[j] < p:
                discount = prices[j]
                break
        answer.append(p - discount)
    return answer

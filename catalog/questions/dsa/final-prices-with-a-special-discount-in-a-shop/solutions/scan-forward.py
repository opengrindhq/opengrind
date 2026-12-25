def final_prices(prices: list[int]) -> list[int]:
    answer = []
    for i, p in enumerate(prices):
        discount = 0
        for j in range(i + 1, len(prices)):
            if prices[j] <= p:
                discount = prices[j]
                break
        pay = p - discount
        answer.append(pay)
    return answer

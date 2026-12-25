def final_prices(prices: list[int]) -> list[int]:
    answer = list(prices)
    waiting = []  # indices of items still waiting for a discount; the dearest is on top
    for j, price in enumerate(prices):
        # This price is the first one at most as high as the waiting item's, so it is the discount.
        while waiting and prices[waiting[-1]] >= price:
            i = waiting.pop()
            pay = prices[i] - price
            answer[i] = pay
        waiting.append(j)
    return answer

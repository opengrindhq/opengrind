def final_prices(prices: list[int]) -> list[int]:
    answer = list(prices)
    waiting = []  # indices of items still looking for a discount
    for j, price in enumerate(prices):
        # The first later price at most as high as a waiting item's price is its discount.
        while waiting and prices[waiting[-1]] >= price:
            i = waiting.pop()
            answer[i] = prices[i] - price
        waiting.append(j)
    return answer

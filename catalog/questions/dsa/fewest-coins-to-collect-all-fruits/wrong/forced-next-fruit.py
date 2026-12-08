def minimum_coins(prices: list[int]) -> int:
    # Wrong on purpose: after buying a fruit, the next purchase is always the first fruit past its free block.
    total = 0
    fruit = 1
    while fruit <= len(prices):
        total += prices[fruit - 1]
        fruit = 2 * fruit + 1
    return total

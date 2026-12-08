def minimum_numbers(num: int, k: int) -> int:
    # Coin change: every positive number that ends in k is a coin, and we want the fewest coins that make num.
    coins = [v for v in range(1, num + 1) if v % 10 == k]
    INF = float("inf")
    fewest = [0] + [INF] * num
    for total in range(1, num + 1):
        for coin in coins:
            if coin <= total and fewest[total - coin] + 1 < fewest[total]:
                fewest[total] = fewest[total - coin] + 1
    return -1 if fewest[num] == INF else fewest[num]

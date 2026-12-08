def count_orders(n: int) -> int:
    MOD = 10**9 + 7
    ways = 1
    for i in range(1, n + 1):
        # The new pickup and delivery take two of the 2i positions, with the pickup first: i * (2i - 1) ways.
        ways = ways * i * (2 * i - 1) % MOD
    return ways

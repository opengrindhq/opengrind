def count_orders(n: int) -> int:
    MOD = 10**9 + 7
    ways = 1
    for i in range(1, n + 1):
        events = 2 * i
        others = events - 1
        # The new pickup and delivery take two of the places. Half of those picks have the pickup first.
        pairs = events * others // 2
        ways = ways * pairs % MOD
    return ways

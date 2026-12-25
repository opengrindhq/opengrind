def count_orders(n: int) -> int:
    MOD = 10**9 + 7
    lists = [[]]
    for i in range(1, n + 1):
        events = 2 * i
        longer = []
        for old in lists:
            for pickup in range(events - 1):
                for delivery in range(pickup + 1, events):
                    # The pair takes these two places; the old events fill the rest in their old order.
                    made = old[:pickup] + [f"P{i}"] + old[pickup:delivery - 1] + [f"D{i}"] + old[delivery - 1:]
                    longer.append(made)
        lists = longer
    return len(lists) % MOD

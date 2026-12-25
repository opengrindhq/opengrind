def time_required_to_buy(tickets: list[int], k: int) -> int:
    target = tickets[k]
    total = 0
    for i, t in enumerate(tickets):
        # Anyone behind k misses the last round: k buys before them in it and is done.
        cap = target if i <= k else target - 1
        share = min(t, cap)
        total += share
    return total

def time_required_to_buy(tickets: list[int], k: int) -> int:
    target = tickets[k]
    total = 0
    for i, t in enumerate(tickets):
        if i <= k:
            total += min(t, target)
        else:
            total += min(t, target - 1)
    return total

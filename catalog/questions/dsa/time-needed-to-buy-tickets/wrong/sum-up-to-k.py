def time_required_to_buy(tickets: list[int], k: int) -> int:
    # Wrong on purpose: assumes everyone at or before k buys all their tickets, and ignores everyone behind.
    return sum(tickets[: k + 1])

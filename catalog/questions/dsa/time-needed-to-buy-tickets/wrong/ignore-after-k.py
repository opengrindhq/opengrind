def time_required_to_buy(tickets: list[int], k: int) -> int:
    # Wrong on purpose: caps everyone at tickets[k], including those behind k who should get one fewer.
    cap = tickets[k]
    return sum(min(t, cap) for t in tickets)

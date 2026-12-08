def unserved_customers(customer_ids: list[int], quantities: list[int], bids: list[int], times: list[int], inventory: int) -> list[int]:
    # Wrong on purpose: serve each customer's whole request before starting the next one.
    order = sorted(range(len(customer_ids)), key=lambda i: (-bids[i], times[i]))
    left = inventory
    got = [0] * len(customer_ids)
    for i in order:
        take = min(quantities[i], left)
        got[i] = take
        left -= take
    return sorted(customer_ids[i] for i in range(len(customer_ids)) if got[i] == 0)

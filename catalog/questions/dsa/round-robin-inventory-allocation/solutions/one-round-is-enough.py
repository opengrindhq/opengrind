def unserved_customers(customer_ids: list[int], quantities: list[int], bids: list[int], times: list[int], inventory: int) -> list[int]:
    # Highest bid first; equal bids go by the earlier time.
    order = sorted(range(len(customer_ids)), key=lambda c: (-bids[c], times[c]))
    left = inventory
    unserved = []
    # Nobody gives a unit back, so whoever gets one in the first round is served for good.
    for i in order:
        if quantities[i] > 0 and left > 0:
            left -= 1
        else:
            unserved.append(customer_ids[i])
    return sorted(unserved)

def unserved_customers(customer_ids: list[int], quantities: list[int], bids: list[int], times: list[int], inventory: int) -> list[int]:
    n = len(customer_ids)
    # Highest bid first; equal bids go by the earlier time.
    order = sorted(range(n), key=lambda c: (-bids[c], times[c]))
    got = [0] * n
    left = inventory
    gave = True
    # Keep going round until the stock is gone or nobody wants more.
    while left > 0 and gave:
        gave = False
        for i in order:
            if left == 0:
                break
            if got[i] < quantities[i]:
                got[i] += 1
                left -= 1
                gave = True
    return sorted(customer_ids[c] for c in range(n) if got[c] == 0)

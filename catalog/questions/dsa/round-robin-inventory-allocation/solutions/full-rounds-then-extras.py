def unserved_customers(customer_ids: list[int], quantities: list[int], bids: list[int], times: list[int], inventory: int) -> list[int]:
    def units_needed(k: int) -> int:
        return sum(min(q, k) for q in quantities)

    # Largest k such that every customer can get min(quantity, k) units.
    lo, hi = 0, max(quantities)
    while lo < hi:
        mid = (lo + hi + 1) // 2
        needed = units_needed(mid)
        if needed <= inventory:
            lo = mid
        else:
            hi = mid - 1

    got = [min(q, lo) for q in quantities]
    left = inventory - units_needed(lo)
    # The leftover units go one each to the first customers in priority order who still want more.
    order = sorted(range(len(customer_ids)), key=lambda c: (-bids[c], times[c]))
    for i in order:
        if left == 0:
            break
        if quantities[i] > lo:
            got[i] += 1
            left -= 1
    return sorted(customer_ids[c] for c in range(len(customer_ids)) if got[c] == 0)

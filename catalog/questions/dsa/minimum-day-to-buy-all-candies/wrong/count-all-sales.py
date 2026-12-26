def min_day_to_buy_all(counts: list[int], offer_days: list[int], offer_types: list[int]) -> int:
    # Wrong on purpose: every kind with a sale by the target day counts all its candies as sale candies.
    total = sum(counts)
    for day in range(1, 2 * total + 1):
        on_sale = {c for d, c in zip(offer_days, offer_types) if d <= day}
        sale = sum(counts[c] for c in on_sale)
        cost = 2 * total - sale
        if cost <= day:
            return day
    return 2 * total

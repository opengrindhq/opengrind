def min_day_to_buy_all(counts: list[int], offer_days: list[int], offer_types: list[int]) -> int:
    # Wrong on purpose: each sale offer is assumed to cover exactly one candy.
    total = sum(counts)
    for day in range(1, 2 * total + 1):
        sale = sum(1 for d in offer_days if d <= day)
        if 2 * total - min(sale, total) <= day:
            return day
    return 2 * total

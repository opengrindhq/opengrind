def min_day_to_buy_all(counts: list[int], offer_days: list[int], offer_types: list[int]) -> int:
    total = sum(counts)

    def enough(day: int) -> bool:
        need = 2 * total - day  # sale candies needed: each one saves a coin
        if need <= 0:
            return True
        best = [0] * len(counts)  # last sale day of each kind, up to `day`
        for d, c in zip(offer_days, offer_types):
            if d <= day and d > best[c]:
                best[c] = d
        events = sorted(((best[c], counts[c]) for c in range(len(counts)) if best[c] > 0), reverse=True)
        cur = day     # coins 1..cur are not looked at yet
        pool = 0      # candies waiting for a coin
        sale = 0      # sale candies that fit
        for d, amount in events:
            k = min(pool, cur - d)
            sale += k
            pool -= k
            pool += amount
            cur = d
        sale += min(pool, cur)
        return sale >= need

    for day in range(1, 2 * total + 1):
        if enough(day):
            return day
    return 2 * total

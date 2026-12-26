def min_day_to_buy_all(counts: list[int], offer_days: list[int], offer_types: list[int]) -> int:
    total = sum(counts)
    # Offers sorted latest day first, once, so each check reads them in the order it needs.
    pairs = sorted(zip(offer_days, offer_types), reverse=True)

    def enough(day: int) -> bool:
        need = 2 * total - day  # sale candies needed: each one saves a coin
        if need <= 0:
            return True
        taken = bytearray(len(counts))  # kinds whose last sale up to `day` is already read
        cur = day     # coins 1..cur are not looked at yet
        pool = 0      # candies waiting for a coin
        sale = 0      # sale candies that fit
        for d, c in pairs:
            if d > day or taken[c]:
                continue
            taken[c] = 1
            k = min(pool, cur - d)
            sale += k
            pool -= k
            pool += counts[c]
            cur = d
        sale += min(pool, cur)
        return sale >= need

    lo, hi = 1, 2 * total
    while lo < hi:
        mid = (lo + hi) // 2
        if enough(mid):
            hi = mid
        else:
            lo = mid + 1
    return lo

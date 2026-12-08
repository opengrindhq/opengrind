def min_day_to_buy_all(counts: list[int], offer_days: list[int], offer_types: list[int]) -> int:
    total = sum(counts)
    # Offers sorted latest day first, once, so each check reads them in the order it needs.
    pairs = sorted(zip(offer_days, offer_types), reverse=True)

    def enough(day: int) -> bool:
        need = 2 * total - day  # sale candies needed to finish by this day
        if need <= 0:
            return True
        taken = bytearray(len(counts))  # kinds whose latest sale up to `day` is already used
        cur = day     # coin slots 1..cur are still free
        pool = 0      # sale candies that can take a free slot at or below their sale day
        sale = 0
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

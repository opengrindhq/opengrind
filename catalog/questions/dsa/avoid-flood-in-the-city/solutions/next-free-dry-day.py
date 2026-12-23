from bisect import bisect_right


def avoid_flood(rains: list[int]) -> list[int]:
    n = len(rains)
    dry_days = [day for day in range(n) if rains[day] == 0]
    m = len(dry_days)
    # next_free[k] leads to the first dry day from the k-th on that no lake has claimed yet; m means none is left.
    next_free = list(range(m + 1))

    def find(k: int) -> int:
        while next_free[k] != k:
            next_free[k] = next_free[next_free[k]]
            k = next_free[k]
        return k

    ans = [-1] * n
    last_rain = {}
    for day, lake in enumerate(rains):
        if lake == 0:
            continue
        if lake in last_rain:
            # The lake is full, so a dry day must fall after its last rain and before this one.
            last = last_rain[lake]
            first = bisect_right(dry_days, last)
            k = find(first)
            if k == m or dry_days[k] > day:
                return []
            next_free[k] = k + 1
            ans[dry_days[k]] = lake
        last_rain[lake] = day
    # A lake nobody needs can be dried for nothing: no lake above the largest rain ever rains.
    spare = max(rains) + 1
    for spare_day in dry_days:
        if ans[spare_day] == -1:
            ans[spare_day] = spare
    return ans

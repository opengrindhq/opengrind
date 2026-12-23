def avoid_flood(rains: list[int]) -> list[int]:
    n = len(rains)
    ans = [-1] * n
    used = [False] * n
    last_rain = {}
    for day, lake in enumerate(rains):
        if lake == 0:
            continue
        if lake in last_rain:
            # The lake is full. Walk forward from its last rain and take the first dry day nobody has claimed yet.
            last = last_rain[lake]
            for d in range(last + 1, day):
                if rains[d] == 0 and not used[d]:
                    used[d] = True
                    ans[d] = lake
                    break
            else:
                return []
        last_rain[lake] = day
    # A dry day nobody claimed gets a lake that never rains: any number above the largest one.
    spare = max(rains) + 1
    for spare_day in range(n):
        if rains[spare_day] == 0 and ans[spare_day] == -1:
            ans[spare_day] = spare
    return ans

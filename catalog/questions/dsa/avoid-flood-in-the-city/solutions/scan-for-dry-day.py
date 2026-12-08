def avoid_flood(rains: list[int]) -> list[int]:
    n = len(rains)
    ans = [-1] * n
    used = [False] * n
    last_rain = {}
    for day, lake in enumerate(rains):
        if lake == 0:
            continue
        if lake in last_rain:
            # Walk forward from the lake's last rain and take the first dry day nobody has claimed yet.
            for d in range(last_rain[lake] + 1, day):
                if rains[d] == 0 and not used[d]:
                    used[d] = True
                    ans[d] = lake
                    break
            else:
                return []
        last_rain[lake] = day
    spare = max(rains) + 1
    for d in range(n):
        if rains[d] == 0 and ans[d] == -1:
            ans[d] = spare
    return ans

def avoid_flood(rains: list[int]) -> list[int]:
    # Wrong on purpose: on a dry day, dry the lake that was filled most recently.
    ans, full = [], []
    for lake in rains:
        if lake > 0:
            if lake in full:
                return []
            full.append(lake)
            ans.append(-1)
        elif full:
            ans.append(full.pop())
        else:
            ans.append(1)
    return ans

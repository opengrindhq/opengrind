def unhappy_friends(n: int, preferences: list[list[int]], pairs: list[list[int]]) -> int:
    # Wrong on purpose: counts anyone who ranks someone above their partner, without checking that someone's wish.
    partner = [0] * n
    for a, b in pairs:
        partner[a] = b
        partner[b] = a
    unhappy = 0
    for x in range(n):
        for u in preferences[x]:
            if u == partner[x]:
                break
            unhappy += 1
            break
    return unhappy

def unhappy_friends(n: int, preferences: list[list[int]], pairs: list[list[int]]) -> int:
    partner = [0] * n
    for a, b in pairs:
        partner[a] = b
        partner[b] = a
    # rank[u][v] is where v sits in u's list. Smaller means u likes v more.
    rank = [[0] * n for _ in range(n)]
    for u in range(n):
        for position, v in enumerate(preferences[u]):
            rank[u][v] = position
    unhappy = 0
    for x in range(n):
        # Only the people x ranks above its partner are worth checking.
        for u in preferences[x]:
            if u == partner[x]:
                break
            if rank[u][x] < rank[u][partner[u]]:
                unhappy += 1
                break
    return unhappy

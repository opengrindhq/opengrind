def unhappy_friends(n: int, preferences: list[list[int]], pairs: list[list[int]]) -> int:
    partner = [0] * n
    for a, b in pairs:
        partner[a] = b
        partner[b] = a
    # rank[person][other] is where other sits in person's list. Smaller means liked more.
    rank = [[0] * n for _ in range(n)]
    for person in range(n):
        for place, other in enumerate(preferences[person]):
            rank[person][other] = place
    unhappy = 0
    for x in range(n):
        # Only the people x ranks above its partner are worth checking.
        for u in preferences[x]:
            if u == partner[x]:
                break
            x_rank = rank[u][x]
            partner_rank = rank[u][partner[u]]
            if x_rank < partner_rank:  # u would rather be with x too
                unhappy += 1
                break
    return unhappy

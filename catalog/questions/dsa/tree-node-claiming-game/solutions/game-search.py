def can_win(n, edges, start):
    adj = [0] * n  # bit b of adj[a] is on when a and b are joined
    for a, b in edges:
        adj[a] |= 1 << b
        adj[b] |= 1 << a
    full = (1 << n) - 1
    memo = {}

    # The first player's nodes minus the second player's at the end, when both play their best from here.
    def final_lead(mine, theirs, turn, passed):
        key = (mine, theirs, turn, passed)
        if key in memo:
            return memo[key]
        unclaimed = full & ~(mine | theirs)
        own = mine if turn == 0 else theirs
        reach = 0
        for i in range(n):
            if own >> i & 1:
                reach |= adj[i]
        claims = reach & unclaimed
        if unclaimed == 0 or (claims == 0 and passed):
            mine_count = bin(mine).count("1")
            theirs_count = bin(theirs).count("1")
            lead = mine_count - theirs_count
        elif claims == 0:
            lead = final_lead(mine, theirs, 1 - turn, True)
        else:
            leads = []
            for i in range(n):
                if claims >> i & 1:
                    if turn == 0:
                        leads.append(final_lead(mine | 1 << i, theirs, 1, False))
                    else:
                        leads.append(final_lead(mine, theirs | 1 << i, 0, False))
            lead = max(leads) if turn == 0 else min(leads)
        memo[key] = lead
        return lead

    openings = []  # the final lead after each first claim
    for first in range(n):
        if first != start:
            openings.append(final_lead(1 << first, 1 << start, 1, False))
    best = max(openings)
    return best > 0

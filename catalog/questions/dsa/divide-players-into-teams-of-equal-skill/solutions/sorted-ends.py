def divide_players(skill):
    ranked = sorted(skill)
    n = len(ranked)
    target = ranked[0] + ranked[n - 1]
    total = 0
    for i in range(n // 2):
        j = n - 1 - i
        weaker, stronger = ranked[i], ranked[j]
        team = weaker + stronger
        # The weakest and strongest players left must share a team, so a wrong sum ends it.
        if team != target:
            return -1
        product = weaker * stronger
        total += product
    return total

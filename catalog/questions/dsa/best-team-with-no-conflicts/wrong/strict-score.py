def best_team_score(scores: list[int], ages: list[int]) -> int:
    # Wrong on purpose: a player may follow only someone with a strictly lower score, so ties are refused.
    order = sorted(range(len(scores)), key=lambda i: (ages[i], scores[i]))
    best = []
    for pos, i in enumerate(order):
        top = 0
        for prev in range(pos):
            j = order[prev]
            if scores[j] < scores[i]:
                top = max(top, best[prev])
        best.append(scores[i] + top)
    return max(best)

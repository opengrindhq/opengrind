def best_team_score(scores: list[int], ages: list[int]) -> int:
    # Wrong on purpose: a player may follow only someone of a strictly younger age, so same-age players never share a squad.
    order = sorted(range(len(scores)), key=lambda i: (ages[i], scores[i]))
    best = []
    for pos, i in enumerate(order):
        top = 0
        for prev in range(pos):
            j = order[prev]
            if ages[j] < ages[i] and scores[j] <= scores[i]:
                top = max(top, best[prev])
        best.append(scores[i] + top)
    return max(best)

def best_team_score(scores: list[int], ages: list[int]) -> int:
    # Wrong on purpose: a player joins only squads whose last player is strictly younger, so players of the same age never share one.
    order = sorted(range(len(scores)), key=lambda i: (ages[i], scores[i]))
    best = []
    for pos, i in enumerate(order):
        score = scores[i]
        top = 0
        for prev in range(pos):
            j = order[prev]
            if ages[j] < ages[i] and scores[j] <= score:
                top = max(top, best[prev])
        best.append(score + top)
    return max(best)

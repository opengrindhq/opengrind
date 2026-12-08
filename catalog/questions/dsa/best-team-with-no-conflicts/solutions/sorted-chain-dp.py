def best_team_score(scores: list[int], ages: list[int]) -> int:
    order = sorted(range(len(scores)), key=lambda i: (ages[i], scores[i]))
    best = [0] * len(order)
    for pos, i in enumerate(order):
        top = 0
        for prev in range(pos):
            j = order[prev]
            # A player may follow only someone whose score is no higher: a younger player must not outscore them.
            if scores[j] <= scores[i] and best[prev] > top:
                top = best[prev]
        best[pos] = scores[i] + top
    return max(best)

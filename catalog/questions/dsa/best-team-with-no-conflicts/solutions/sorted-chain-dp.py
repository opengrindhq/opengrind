def best_team_score(scores: list[int], ages: list[int]) -> int:
    order = sorted(range(len(scores)), key=lambda i: (ages[i], scores[i]))
    best = [0] * len(order)
    for pos, i in enumerate(order):
        score = scores[i]
        top = 0
        for prev in range(pos):
            j = order[prev]
            # The last player so far has the highest score, so not falling below it means no clash at all.
            if scores[j] <= score and best[prev] > top:
                top = best[prev]
        best[pos] = score + top
    return max(best)

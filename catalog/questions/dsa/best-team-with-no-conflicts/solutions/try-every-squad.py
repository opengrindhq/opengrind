def best_team_score(scores: list[int], ages: list[int]) -> int:
    n = len(scores)
    best = 0
    for mask in range(1, 1 << n):
        team = [i for i in range(n) if mask >> i & 1]
        if any(ages[i] < ages[j] and scores[i] > scores[j] for i in team for j in team):
            continue
        best = max(best, sum(scores[i] for i in team))
    return best

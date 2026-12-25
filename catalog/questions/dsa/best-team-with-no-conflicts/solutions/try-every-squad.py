def best_team_score(scores: list[int], ages: list[int]) -> int:
    n = len(scores)
    best = 0
    for mask in range(1, 1 << n):
        # Each bit of mask says whether that player is in the squad.
        squad = [i for i in range(n) if mask >> i & 1]
        clash = any(ages[i] < ages[j] and scores[i] > scores[j] for i in squad for j in squad)
        if clash:
            continue
        total = sum(scores[i] for i in squad)
        best = max(best, total)
    return best

def new21_game(n: int, k: int, max_pts: int) -> float:
    if k == 0:
        return 1.0
    # chance[t] is the chance that her total is ever t.
    chance = [0.0] * (n + 1)
    chance[0] = 1.0
    answer = 0.0
    for t in range(1, n + 1):
        total = 0.0
        for step in range(1, max_pts + 1):
            back = t - step
            if 0 <= back < k:
                total += chance[back]
        chance[t] = total / max_pts
        if t >= k:
            answer += chance[t]
    return answer

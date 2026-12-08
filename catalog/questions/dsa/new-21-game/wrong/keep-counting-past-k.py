def new21_game(n: int, k: int, max_pts: int) -> float:
    # Wrong on purpose: every total goes into the window, including totals at or past k.
    if k == 0 or n >= k + max_pts - 1:
        return 1.0
    chance = [0.0] * (n + 1)
    chance[0] = 1.0
    window = 1.0
    answer = 0.0
    for t in range(1, n + 1):
        chance[t] = window / max_pts
        window += chance[t]
        if t - max_pts >= 0:
            window -= chance[t - max_pts]
        if t >= k:
            answer += chance[t]
    return answer

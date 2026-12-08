def min_difficulty(job_difficulty: list[int], d: int) -> int:
    # Wrong on purpose: a day may be left empty, and an empty day costs nothing.
    n = len(job_difficulty)
    INF = float("inf")
    best = [0] + [INF] * n
    for _ in range(d):
        new = [INF] * (n + 1)
        for i in range(n + 1):
            hardest = 0
            for j in range(i, -1, -1):
                if j < i:
                    hardest = max(hardest, job_difficulty[j])
                new[i] = min(new[i], best[j] + hardest)
        best = new
    return best[n]

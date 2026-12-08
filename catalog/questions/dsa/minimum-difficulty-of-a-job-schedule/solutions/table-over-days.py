def min_difficulty(job_difficulty: list[int], d: int) -> int:
    n = len(job_difficulty)
    if n < d:
        return -1
    INF = float("inf")
    # best[i]: lowest total for the first i jobs over the days handled so far.
    best = [0] + [INF] * n
    for _ in range(d):
        new = [INF] * (n + 1)
        for i in range(1, n + 1):
            hardest = 0
            # The newest day covers jobs j to i - 1. Walk j back, keeping the hardest job seen.
            for j in range(i - 1, -1, -1):
                hardest = max(hardest, job_difficulty[j])
                new[i] = min(new[i], best[j] + hardest)
        best = new
    return best[n]

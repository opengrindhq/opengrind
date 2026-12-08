def mincost_to_hire_workers(quality: list[int], wage: list[int], k: int) -> float:
    # Try each worker as the one with the highest rate. Everyone can be paid at that rate, so take
    # the k smallest qualities among the workers whose wage is covered at that rate.
    n = len(quality)
    best = float("inf")
    for captain in range(n):
        rate = wage[captain] / quality[captain]
        allowed = sorted(quality[j] for j in range(n) if wage[j] / quality[j] <= rate)
        if len(allowed) >= k:
            best = min(best, rate * sum(allowed[:k]))
    return best

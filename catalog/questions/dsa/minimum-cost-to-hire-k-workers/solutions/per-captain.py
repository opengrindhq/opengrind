def mincost_to_hire_workers(quality: list[int], wage: list[int], k: int) -> float:
    n = len(quality)
    rates = [wage[i] / quality[i] for i in range(n)]  # the least each worker takes per unit of quality
    best = float("inf")
    for i in range(n):
        rate = rates[i]  # worker i sets the rate for the whole group
        allowed = sorted(quality[j] for j in range(n) if rates[j] <= rate)
        if len(allowed) >= k:
            kept = allowed[:k]  # the k smallest qualities are the cheapest at this rate
            total = sum(kept)
            cost = rate * total
            best = min(best, cost)
    return best

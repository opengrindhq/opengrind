def mincost_to_hire_workers(quality: list[int], wage: list[int], k: int) -> float:
    # Wrong on purpose: takes the first k workers by rate and pays them all at the last one's rate.
    order = sorted(range(len(quality)), key=lambda i: wage[i] / quality[i])[:k]
    rate = wage[order[-1]] / quality[order[-1]]
    return rate * sum(quality[i] for i in order)

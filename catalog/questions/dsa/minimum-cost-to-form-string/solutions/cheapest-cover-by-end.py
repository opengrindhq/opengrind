def min_cost_to_form(parts: list[str], costs: list[int], target: str) -> int:
    n = len(target)
    INF = float('inf')
    best = [INF] * (n + 1)
    best[0] = 0
    for end in range(1, n + 1):
        for part, cost in zip(parts, costs):
            start = end - len(part)
            if start < 0 or target[start:end] != part:
                continue
            # Any cover reaching at least `start` can be followed by this part.
            cheapest = min(best[start:end])
            if cheapest + cost < best[end]:
                best[end] = cheapest + cost
    return -1 if best[n] == INF else int(best[n])

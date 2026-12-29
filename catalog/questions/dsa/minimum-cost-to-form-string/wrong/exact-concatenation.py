def min_cost_to_form(parts: list[str], costs: list[int], target: str) -> int:
    # Wrong on purpose: each part must start exactly where the previous one ended, so overlaps are never used.
    n = len(target)
    INF = float("inf")
    best = [0] + [INF] * n
    for end in range(1, n + 1):
        for part, cost in zip(parts, costs):
            start = end - len(part)
            if start < 0 or target[start:end] != part:
                continue
            total = best[start] + cost
            best[end] = min(best[end], total)
    return -1 if best[n] == INF else best[n]

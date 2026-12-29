def min_cost_to_form(parts: list[str], costs: list[int], target: str) -> int:
    n = len(target)
    INF = float("inf")
    best = [0] + [INF] * n  # best[i]: the least cost to cover the first i letters
    for end in range(1, n + 1):
        for part, cost in zip(parts, costs):
            start = end - len(part)
            if start < 0 or target[start:end] != part:
                continue
            # The cover before this part may stop anywhere from start to end - 1. Take the cheapest.
            reach = start
            for q in range(start + 1, end):
                if best[q] < best[reach]:
                    reach = q
            cheapest = best[reach]
            total = cheapest + cost
            best[end] = min(best[end], total)
    return -1 if best[n] == INF else best[n]

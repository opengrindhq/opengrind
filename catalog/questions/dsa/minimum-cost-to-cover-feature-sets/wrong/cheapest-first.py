def min_costs(cost: list[int], features: list[int]) -> list[int]:
    # Wrong on purpose: take the k cheapest models and hope they cover both features.
    order = sorted(range(len(cost)), key=lambda i: cost[i])
    result = []
    for k in range(1, len(cost) + 1):
        chosen = order[:k]
        mask = 0
        for i in chosen:
            mask |= features[i]
        result.append(sum(cost[i] for i in chosen) if mask == 3 else -1)
    return result

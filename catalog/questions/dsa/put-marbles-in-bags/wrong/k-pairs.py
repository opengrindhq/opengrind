def put_marbles(weights: list[int], k: int) -> int:
    # Wrong on purpose: takes k cut costs from each end instead of k - 1, which is off by one.
    costs = sorted(weights[i] + weights[i + 1] for i in range(len(weights) - 1))
    return sum(costs[-k:]) - sum(costs[:k])

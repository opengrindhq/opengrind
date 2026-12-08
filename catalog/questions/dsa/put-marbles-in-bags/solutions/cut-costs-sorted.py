def put_marbles(weights: list[int], k: int) -> int:
    if k == 1:
        return 0
    costs = sorted(weights[i] + weights[i + 1] for i in range(len(weights) - 1))
    cuts = k - 1
    return sum(costs[-cuts:]) - sum(costs[:cuts])

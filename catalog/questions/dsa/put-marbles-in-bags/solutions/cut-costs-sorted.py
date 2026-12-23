def put_marbles(weights: list[int], k: int) -> int:
    if k == 1:
        return 0
    # A cut between two marbles adds both of their weights to the score.
    costs = []
    for i in range(len(weights) - 1):
        left, right = weights[i], weights[i + 1]
        cost = left + right
        costs.append(cost)
    ranked = sorted(costs)
    cuts = k - 1
    top_sum = bottom_sum = 0
    for j in range(cuts):
        top = ranked[-1 - j]
        bottom = ranked[j]
        top_sum += top
        bottom_sum += bottom
    return top_sum - bottom_sum

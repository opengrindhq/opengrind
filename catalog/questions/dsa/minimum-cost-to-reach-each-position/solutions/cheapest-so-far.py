def min_costs(cost: list[int]) -> list[int]:
    answer = []
    best = cost[0]
    for fee in cost:
        best = min(best, fee)
        answer.append(best)
    return answer

def max_budgeted_and(capacities: list[int], deployment_size: int, budget: int) -> int:
    # Wrong on purpose: take the largest capacities and AND them, ignoring the budget.
    chosen = sorted(capacities, reverse=True)[:deployment_size]
    answer = chosen[0]
    for value in chosen[1:]:
        answer &= value
    return answer

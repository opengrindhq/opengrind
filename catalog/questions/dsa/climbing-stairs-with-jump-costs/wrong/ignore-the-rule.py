def min_climb_cost(stairs: int, cost_one: int, cost_two: int, cost_three: int) -> int:
    # Wrong on purpose: any jump may follow any other, so long jumps can run back to back.
    best = [0] * (stairs + 1)
    for i in range(1, stairs + 1):
        options = [best[i - 1] + cost_one]
        if i >= 2:
            options.append(best[i - 2] + cost_two)
        if i >= 3:
            options.append(best[i - 3] + cost_three)
        best[i] = min(options)
        jump = options.index(best[i]) + 1  # the size of the jump it chose, only for reading along
        start = i - jump
    return best[stairs]

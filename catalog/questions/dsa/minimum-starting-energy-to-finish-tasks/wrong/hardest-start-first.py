def minimum_effort(tasks: list[list[int]]) -> int:
    # Wrong on purpose: the tasks that need the most energy to start go first, ignoring what they cost.
    order = sorted(tasks, key=lambda t: t[1], reverse=True)
    best = 0
    spent = 0
    for actual, minimum in order:
        need = spent + minimum
        best = max(best, need)
        spent += actual
    return best

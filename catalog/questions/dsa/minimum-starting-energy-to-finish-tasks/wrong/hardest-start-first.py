def minimum_effort(tasks: list[list[int]]) -> int:
    # Wrong on purpose: the tasks that need the most energy to start go first, ignoring what they cost.
    best = 0
    spent = 0
    for actual, minimum in sorted(tasks, key=lambda t: t[1], reverse=True):
        best = max(best, spent + minimum)
        spent += actual
    return best

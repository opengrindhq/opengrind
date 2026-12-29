def minimum_effort(tasks: list[list[int]]) -> int:
    # A task's margin is the energy it needs but doesn't spend. The widest margin goes first,
    # while the least has been spent.
    order = sorted(tasks, key=lambda t: t[1] - t[0], reverse=True)
    best = 0
    spent = 0
    for actual, minimum in order:
        need = spent + minimum
        best = max(best, need)
        spent += actual
    return best

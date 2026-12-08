def minimum_effort(tasks: list[list[int]]) -> int:
    # A task with a big gap between its start requirement and its cost is the hardest to fit in late,
    # so it goes first, while there is still the most energy to spare.
    best = 0
    spent = 0
    for actual, minimum in sorted(tasks, key=lambda t: t[1] - t[0], reverse=True):
        best = max(best, spent + minimum)
        spent += actual
    return best

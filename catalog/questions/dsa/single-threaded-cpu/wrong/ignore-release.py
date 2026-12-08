def get_order(tasks: list[list[int]]) -> list[int]:
    # Wrong on purpose: the shortest task overall goes first, even if it is not released yet.
    return sorted(range(len(tasks)), key=lambda i: (tasks[i][1], i))

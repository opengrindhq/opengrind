def get_order(tasks: list[list[int]]) -> list[int]:
    # Wrong on purpose: tasks run in release order, and their durations are never compared.
    return sorted(range(len(tasks)), key=lambda i: (tasks[i][0], i))

def task_scheduler_i_i(tasks: list[int], space: int) -> int:
    # Day by day: a task waits while its type is still cooling down.
    day = 0
    ready_on = {}
    for task in tasks:
        day += 1
        while ready_on.get(task, 0) > day:
            day += 1
        ready_on[task] = day + space + 1
    return day

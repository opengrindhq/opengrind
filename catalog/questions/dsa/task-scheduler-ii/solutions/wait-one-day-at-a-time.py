def task_scheduler_i_i(tasks: list[int], space: int) -> int:
    # Day by day: a task waits while its type is still resting.
    day = 0
    ready_on = {}
    for i, task in enumerate(tasks):
        ready = ready_on.get(task, 1)
        today = day + 1
        while today < ready:
            today += 1
        day = today
        ready_on[task] = day + space + 1
    return day

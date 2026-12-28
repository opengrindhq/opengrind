def task_scheduler_i_i(tasks: list[int], space: int) -> int:
    day = 0
    last_day = {}
    for i, task in enumerate(tasks):
        next_day = day + 1
        ready = 1  # a new type has no rest to wait out
        if task in last_day:
            last = last_day[task]
            ready = last + space + 1
        day = max(next_day, ready)
        last_day[task] = day
    return day

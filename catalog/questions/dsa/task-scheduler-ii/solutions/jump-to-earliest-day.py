def task_scheduler_i_i(tasks: list[int], space: int) -> int:
    day = 0
    last_day = {}
    for task in tasks:
        day += 1
        if task in last_day:
            day = max(day, last_day[task] + space + 1)
        last_day[task] = day
    return day

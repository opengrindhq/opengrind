def task_scheduler_i_i(tasks: list[int], space: int) -> int:
    # Wrong on purpose: the gap is counted in tasks, so breaks already taken don't count toward it.
    last_index = {}
    breaks = 0
    for i, task in enumerate(tasks):
        if task in last_index:
            gap = i - last_index[task]
            if gap <= space:
                breaks += space + 1 - gap
        last_index[task] = i
    return len(tasks) + breaks

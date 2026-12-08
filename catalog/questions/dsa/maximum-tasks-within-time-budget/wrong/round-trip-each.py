def max_tasks(tasks: list[list[int]], total_time: int) -> int:
    # Wrong on purpose: every task gets its own round trip, so shared walks are charged again.
    costs = sorted(2 * position + duration for position, duration in tasks)
    used = 0
    count = 0
    for cost in costs:
        if used + cost > total_time:
            break
        used += cost
        count += 1
    return count

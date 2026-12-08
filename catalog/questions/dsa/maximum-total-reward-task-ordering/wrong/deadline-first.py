def max_total_reward(durations: list[int], deadlines: list[int]) -> int:
    # Wrong on purpose: run tasks in deadline order and score them as they finish.
    order = sorted(range(len(durations)), key=lambda i: deadlines[i])
    total = 0
    elapsed = 0
    for i in order:
        elapsed += durations[i]
        total += deadlines[i] - elapsed
    return total

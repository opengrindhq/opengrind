def assign_tasks(servers: list[int], tasks: list[int]) -> list[int]:
    free_at = [0] * len(servers)
    answers = []
    for j, duration in enumerate(tasks):
        start = max(j, min(free_at))
        # Among the servers free at that second, the lightest, and the lowest index on a tie.
        _, i = min((servers[k], k) for k in range(len(servers)) if free_at[k] <= start)
        answers.append(i)
        free_at[i] = start + duration
    return answers

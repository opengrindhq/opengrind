def assign_tasks(servers: list[int], tasks: list[int]) -> list[int]:
    free_at = [0] * len(servers)  # the second each server is free again
    answers = []
    for j, duration in enumerate(tasks):
        start = max(j, min(free_at))  # the arrival, or the first finish if every server is busy
        server = -1
        for i in range(len(servers)):
            # Free by then, and strictly lighter, so a tie keeps the lower index.
            if free_at[i] <= start and (server == -1 or servers[i] < servers[server]):
                server = i
        finish = start + duration
        free_at[server] = finish
        answers.append(server)
    return answers

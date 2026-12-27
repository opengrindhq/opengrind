import heapq


def assign_tasks(servers: list[int], tasks: list[int]) -> list[int]:
    # Wrong on purpose: a task that has to wait is still treated as starting at its arrival second.
    free = [(weight, i) for i, weight in enumerate(servers)]
    heapq.heapify(free)
    busy = []
    answers = []
    for j, duration in enumerate(tasks):
        while busy and busy[0][0] <= j:
            _, weight, i = heapq.heappop(busy)
            heapq.heappush(free, (weight, i))
        begins = j
        if free:
            weight, server = heapq.heappop(free)
        else:
            begins, weight, server = heapq.heappop(busy)
        finish = j + duration  # the mistake: it should count from begins
        needs_until = begins + duration
        heapq.heappush(busy, (finish, weight, server))
        answers.append(server)
    return answers

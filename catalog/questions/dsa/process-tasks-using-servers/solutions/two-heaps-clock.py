import heapq


def assign_tasks(servers: list[int], tasks: list[int]) -> list[int]:
    free = [(weight, i) for i, weight in enumerate(servers)]  # (weight, index)
    heapq.heapify(free)
    busy = []  # (second the server is free again, index)
    answers = []
    now = 0
    for j, duration in enumerate(tasks):
        now = max(now, j)  # the task arrives at second j, or later if it waited in the queue
        if not free:
            now = max(now, busy[0][0])  # wait for the first busy server to finish
        while busy and busy[0][0] <= now:
            _, done = heapq.heappop(busy)
            heapq.heappush(free, (servers[done], done))
        weight, server = heapq.heappop(free)
        finish = now + duration
        heapq.heappush(busy, (finish, server))
        answers.append(server)
    return answers

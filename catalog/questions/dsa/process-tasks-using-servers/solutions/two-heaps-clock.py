import heapq


def assign_tasks(servers: list[int], tasks: list[int]) -> list[int]:
    free = [(weight, i) for i, weight in enumerate(servers)]  # (weight, index)
    heapq.heapify(free)
    busy = []  # (second the server is free again, weight, index)
    answers = []
    now = 0
    for j, duration in enumerate(tasks):
        now = max(now, j)  # the task arrives at second j, or later if it waited in the queue
        if not free:
            now = max(now, busy[0][0])  # wait for the first busy server to finish
        while busy and busy[0][0] <= now:
            _, weight, i = heapq.heappop(busy)
            heapq.heappush(free, (weight, i))
        weight, i = heapq.heappop(free)
        answers.append(i)
        heapq.heappush(busy, (now + duration, weight, i))
    return answers

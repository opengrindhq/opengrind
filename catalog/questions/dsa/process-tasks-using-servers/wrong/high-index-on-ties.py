import heapq


def assign_tasks(servers: list[int], tasks: list[int]) -> list[int]:
    # Wrong on purpose: among free servers of equal weight, the larger index is taken first.
    free = [(weight, -i) for i, weight in enumerate(servers)]
    heapq.heapify(free)
    busy = []
    answers = []
    now = 0
    for j, duration in enumerate(tasks):
        now = max(now, j)
        if not free:
            now = max(now, busy[0][0])
        while busy and busy[0][0] <= now:
            _, weight, i = heapq.heappop(busy)
            heapq.heappush(free, (weight, -i))
        weight, neg = heapq.heappop(free)
        i = -neg
        answers.append(i)
        heapq.heappush(busy, (now + duration, weight, i))
    return answers

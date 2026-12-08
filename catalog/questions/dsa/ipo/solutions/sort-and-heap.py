import heapq


def find_maximized_capital(k, w, profits, capital):
    projects = sorted(zip(capital, profits))
    n = len(projects)
    affordable = []  # max-heap of profits, stored negated for heapq
    i = 0
    for _ in range(k):
        while i < n and projects[i][0] <= w:
            heapq.heappush(affordable, -projects[i][1])
            i += 1
        if not affordable:
            break
        w += -heapq.heappop(affordable)
    return w

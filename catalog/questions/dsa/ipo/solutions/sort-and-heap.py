import heapq


def find_maximized_capital(k, w, profits, capital):
    projects = sorted(zip(capital, profits))  # least cash needed first
    n = len(projects)
    affordable = []  # a max-heap: heapq puts the smallest first, so each profit goes in behind its negative
    joined = 0  # how many projects have joined the heap so far
    cash = w
    for _ in range(k):
        while joined < n and projects[joined][0] <= cash:
            profit = projects[joined][1]
            heapq.heappush(affordable, (-profit, profit))
            joined += 1
        if not affordable:
            break
        best = heapq.heappop(affordable)[1]
        cash += best
    return cash

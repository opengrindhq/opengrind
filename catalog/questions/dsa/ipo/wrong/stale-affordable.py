import heapq


def find_maximized_capital(k, w, profits, capital):
    # Wrong on purpose: the affordable list is built once, from the starting cash, and never grows.
    affordable = [-p for p, c in zip(profits, capital) if c <= w]
    heapq.heapify(affordable)
    for _ in range(min(k, len(affordable))):
        w += -heapq.heappop(affordable)
    return w

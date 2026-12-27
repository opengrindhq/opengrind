from collections import deque


def exchange_rate(n: int, pairs: list[list[int]], rates: list[float], source: int, target: int) -> float:
    graph = [[] for _ in range(n)]
    for (a, b), rate in zip(pairs, rates):
        back = 1.0 / rate
        graph[a].append((b, rate))
        graph[b].append((a, back))
    amount = [-1.0] * n
    amount[source] = 1.0
    queue = deque([source])
    while queue:
        cur = queue.popleft()
        if cur == target:
            return amount[cur]
        for nxt, buys in graph[cur]:
            bought = amount[cur] * buys
            if amount[nxt] < 0:
                amount[nxt] = bought
                queue.append(nxt)
    return -1.0

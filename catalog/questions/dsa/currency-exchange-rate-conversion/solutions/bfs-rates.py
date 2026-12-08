from collections import deque


def exchange_rate(n: int, pairs: list[list[int]], rates: list[float], source: int, target: int) -> float:
    graph = [[] for _ in range(n)]
    for (a, b), rate in zip(pairs, rates):
        graph[a].append((b, rate))
        graph[b].append((a, 1.0 / rate))
    amount = {source: 1.0}
    queue = deque([source])
    while queue:
        cur = queue.popleft()
        if cur == target:
            return amount[cur]
        for nxt, rate in graph[cur]:
            if nxt not in amount:
                amount[nxt] = amount[cur] * rate
                queue.append(nxt)
    return -1.0

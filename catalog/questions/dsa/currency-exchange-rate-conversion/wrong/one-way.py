from collections import deque


def exchange_rate(n: int, pairs: list[list[int]], rates: list[float], source: int, target: int) -> float:
    # Wrong on purpose: each quote is only followed in the direction it was written.
    if source == target:
        return 1.0
    graph = [[] for _ in range(n)]
    for (a, b), rate in zip(pairs, rates):
        graph[a].append((b, rate))
    amount = {source: 1.0}
    queue = deque([source])
    while queue:
        cur = queue.popleft()
        for nxt, rate in graph[cur]:
            if nxt not in amount:
                amount[nxt] = amount[cur] * rate
                queue.append(nxt)
    return amount.get(target, -1.0)

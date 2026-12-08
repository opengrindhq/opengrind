from collections import deque


def min_conversions(from_codes: list[str], to_codes: list[str], source: str, target: str) -> int:
    if source == target:
        return 0
    graph = {}
    for a, b in zip(from_codes, to_codes):
        graph.setdefault(a, []).append(b)
    dist = {source: 0}
    queue = deque([source])
    while queue:
        cur = queue.popleft()
        for nxt in graph.get(cur, []):
            if nxt not in dist:
                dist[nxt] = dist[cur] + 1
                if nxt == target:
                    return dist[nxt]
                queue.append(nxt)
    return -1

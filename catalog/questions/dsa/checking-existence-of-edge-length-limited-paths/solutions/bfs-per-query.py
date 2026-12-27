from collections import deque


def distance_limited_paths_exist(n, edge_list, queries):
    graph = [[] for _ in range(n)]
    for u, v, dist in edge_list:
        graph[u].append((v, dist))
        graph[v].append((u, dist))
    answer = []
    for p, q, limit in queries:
        seen = [False] * n
        seen[p] = True
        waiting = deque([p])
        found = False
        while waiting:
            node = waiting.popleft()
            if node == q:
                found = True
                break
            for nxt, dist in graph[node]:
                if dist < limit and not seen[nxt]:
                    seen[nxt] = True
                    waiting.append(nxt)
        answer.append(found)
    return answer

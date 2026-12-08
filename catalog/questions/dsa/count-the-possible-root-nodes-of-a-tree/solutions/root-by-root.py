from collections import deque


def root_count(edges, guesses, k):
    n = len(edges) + 1
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    answer = 0
    for root in range(n):
        parent = [-1] * n
        seen = [False] * n
        seen[root] = True
        queue = deque([root])
        while queue:
            u = queue.popleft()
            for w in adj[u]:
                if not seen[w]:
                    seen[w] = True
                    parent[w] = u
                    queue.append(w)
        if sum(1 for u, v in guesses if parent[v] == u) >= k:
            answer += 1
    return answer

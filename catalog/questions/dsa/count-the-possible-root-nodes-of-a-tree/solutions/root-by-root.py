from collections import deque


def root_count(edges, guesses, k):
    n = len(edges) + 1
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    answer = 0
    for root in range(n):
        # Walk outward from this root: whoever finds a node is its parent.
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
        correct = sum(1 for u, v in guesses if parent[v] == u)
        if correct >= k:
            answer += 1
    return answer

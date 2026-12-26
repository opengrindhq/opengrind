from collections import deque


def tree_diameter(n, edges):
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)

    def farthest(start):
        dist = [-1] * n
        dist[start] = 0
        queue = deque([start])
        far = start
        while queue:
            node = queue.popleft()
            if dist[node] > dist[far]:
                far = node
            for nxt in adj[node]:
                if dist[nxt] < 0:
                    dist[nxt] = dist[node] + 1
                    queue.append(nxt)
        return far, dist[far]

    end, _ = farthest(0)
    far, diameter = farthest(end)  # a longest path runs from end to far
    return diameter

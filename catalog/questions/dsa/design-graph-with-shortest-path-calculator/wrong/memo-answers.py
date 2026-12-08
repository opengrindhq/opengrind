class Graph:
    # Wrong on purpose: keeps every answer it has worked out and never drops one when an edge is added.
    def __init__(self, n, edges):
        self.n = n
        self.out = [[] for _ in range(n)]
        self.memo = {}
        for edge in edges:
            self.add_edge(edge)

    def add_edge(self, edge):
        start, end, cost = edge
        self.out[start].append((end, cost))

    def shortest_path(self, node1, node2):
        key = (node1, node2)
        if key not in self.memo:
            self.memo[key] = self.search(node1, node2)
        return self.memo[key]

    def search(self, node1, node2):
        inf = float("inf")
        dist = [inf] * self.n
        dist[node1] = 0
        settled = [False] * self.n
        for _ in range(self.n):
            u = -1
            for v in range(self.n):
                if not settled[v] and dist[v] < inf and (u == -1 or dist[v] < dist[u]):
                    u = v
            if u == -1:
                break
            settled[u] = True
            for v, cost in self.out[u]:
                if dist[u] + cost < dist[v]:
                    dist[v] = dist[u] + cost
        return dist[node2] if dist[node2] < inf else -1

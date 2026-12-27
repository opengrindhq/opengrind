class Graph:
    def __init__(self, n: int, edges: list[list[int]]):
        self.n = n
        self.out = [[] for _ in range(n)]
        for edge in edges:
            self.add_edge(edge)

    def add_edge(self, edge: list[int]) -> None:
        start, end, cost = edge
        self.out[start].append((end, cost))

    def shortest_path(self, node1: int, node2: int) -> int:
        # The node count is at most 100, so a plain scan for the cheapest unsettled node is fast enough.
        INF = float("inf")
        dist = [INF] * self.n
        dist[node1] = 0
        settled = [False] * self.n
        for _ in range(self.n):
            u = -1
            for v in range(self.n):
                if not settled[v] and dist[v] < INF and (u == -1 or dist[v] < dist[u]):
                    u = v
            if u == -1:
                break
            settled[u] = True
            for v, cost in self.out[u]:
                through = dist[u] + cost  # the cost of reaching v by way of u
                if through < dist[v]:
                    dist[v] = through
        return dist[node2] if dist[node2] < INF else -1

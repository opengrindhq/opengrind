def count_pairs_of_connectable_servers(edges: list[list[int]], signal_speed: int) -> list[int]:
    n = len(edges) + 1
    adj = [[] for _ in range(n)]
    for a, b, w in edges:
        adj[a].append((b, w))
        adj[b].append((a, w))
    answer = []
    for center in range(n):
        # Walk the tree from the center to learn each server's distance and the route back to the center.
        parent = {center: None}
        dist = {center: 0}
        order = [center]
        for v in order:
            for u, w in adj[v]:
                if u not in parent:
                    parent[u] = v
                    dist[u] = dist[v] + w
                    order.append(u)

        def route(v):
            cables = set()
            while parent[v] is not None:
                cables.add((min(v, parent[v]), max(v, parent[v])))
                v = parent[v]
            return cables

        good = [v for v in range(n) if v != center and dist[v] % signal_speed == 0]
        count = 0
        for i in range(len(good)):
            for j in range(i + 1, len(good)):
                if route(good[i]).isdisjoint(route(good[j])):
                    count += 1
        answer.append(count)
    return answer

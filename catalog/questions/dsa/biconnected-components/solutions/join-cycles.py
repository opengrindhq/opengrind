def count_biconnected(n: int, edges: list[list[int]]) -> int:
    adj = [[] for _ in range(n + 1)]

    def find_path(start: int, goal: int) -> list[int]:
        came = {start: None}  # node: the node and the edge we reached it by
        queue = [start]
        for here in queue:  # queue grows as it is read
            for to, e in adj[here]:
                if to not in came:
                    came[to] = (here, e)
                    queue.append(to)
        path = []
        while goal in came and goal != start:  # goal is not in came when nothing joins the two
            goal, e = came[goal]
            path.append(e)
        return path

    group = []  # group[i]: the component edge i is in so far
    count = 0
    for e, (u, v) in enumerate(edges):
        path = find_path(v, u)  # the edges on a way from v to u, empty if there is none
        joined = {group[i] for i in path}
        if joined:
            group = [e if g in joined else g for g in group]
        group.append(e)
        count += 1 - len(joined)
        adj[u].append((v, e))
        adj[v].append((u, e))
    return count

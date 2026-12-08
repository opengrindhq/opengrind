from collections import deque


def find_min_height_trees(n: int, edges: list[list[int]]) -> list[int]:
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)

    def height(root: int) -> int:
        depth = {root: 0}
        queue = deque([root])
        while queue:
            x = queue.popleft()
            for y in adj[x]:
                if y not in depth:
                    depth[y] = depth[x] + 1
                    queue.append(y)
        return max(depth.values())

    heights = [height(v) for v in range(n)]
    best = min(heights)
    return [v for v in range(n) if heights[v] == best]

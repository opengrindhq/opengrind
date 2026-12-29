from collections import deque


def collect_coins(coins: list[int], edges: list[list[int]]) -> int:
    n = len(coins)
    if 1 not in coins:
        return 0
    adj = [[] for _ in range(n)]
    for u, v in edges:
        adj[u].append(v)
        adj[v].append(u)
    links = [len(neighbours) for neighbours in adj]
    kept = [True] * n
    stack = [node for node in range(n) if links[node] == 1 and coins[node] == 0]
    while stack:
        leaf = stack.pop()
        kept[leaf] = False
        for near in adj[leaf]:
            if kept[near]:
                links[near] -= 1
                if links[near] == 1 and coins[near] == 0:
                    stack.append(near)
    # What is left is the smallest connected part that holds every coin.
    edges_left = sum(kept) - 1

    def farthest(start):
        dist = [-1] * n
        dist[start] = 0
        queue = deque([start])
        far = start
        while queue:
            node = queue.popleft()
            far = node  # nearest nodes come first, so the last one taken is a farthest
            for near in adj[node]:
                if kept[near] and dist[near] < 0:
                    dist[near] = dist[node] + 1
                    queue.append(near)
        return far, dist[far]

    end, _ = farthest(kept.index(True))
    far, diameter = farthest(end)  # a longest path runs from end to far
    return 2 * edges_left - diameter

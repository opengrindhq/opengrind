from collections import deque


def max_target_nodes(edges1: list[list[int]], edges2: list[list[int]]) -> list[int]:
    # Each tree splits into two colour classes along its edges. Nodes at even distance share a class.
    colour1, sizes1 = two_colour(edges1)
    _, sizes2 = two_colour(edges2)
    # Joining node i to a node of the other tree makes that node's class count only through odd distances,
    # so the best partner is in the smaller class and the larger class of the second tree counts.
    best_partner = max(sizes2)
    return [sizes1[colour1[i]] + best_partner for i in range(len(colour1))]


def two_colour(edges: list[list[int]]) -> tuple[list[int], list[int]]:
    n = len(edges) + 1
    adj = [[] for _ in range(n)]
    for a, b in edges:
        adj[a].append(b)
        adj[b].append(a)
    colour = [-1] * n
    colour[0] = 0
    sizes = [0, 0]
    queue = deque([0])
    while queue:
        v = queue.popleft()
        sizes[colour[v]] += 1
        for u in adj[v]:
            if colour[u] < 0:
                colour[u] = 1 - colour[v]
                queue.append(u)
    return colour, sizes

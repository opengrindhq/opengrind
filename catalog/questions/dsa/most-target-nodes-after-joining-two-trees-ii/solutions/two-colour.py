from collections import deque


def max_target_nodes(edges1: list[list[int]], edges2: list[list[int]]) -> list[int]:
    # Every edge joins the two groups of its tree, so nodes at even distance share a group.
    colour1, sizes1 = two_colour(edges1)
    colour2, sizes2 = two_colour(edges2)
    # Joining i to a node of the second tree counts the group that node is not in. So join the smaller group.
    best_gain = max(sizes2)
    answer = []
    for i in range(len(colour1)):
        own = sizes1[colour1[i]]
        answer.append(own + best_gain)
    return answer


# Gives each node group 0 or 1 so that every edge joins the two groups, and counts each group. Node 0 is in group 0.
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
        for u in adj[v]:
            if colour[u] < 0:
                colour[u] = 1 - colour[v]
                queue.append(u)
        sizes[colour[v]] += 1
    return colour, sizes

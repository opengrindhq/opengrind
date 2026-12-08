from collections import deque


def diameter(root):
    nodes = []
    adjacent = {}
    stack = [root]
    while stack:
        node = stack.pop()
        nodes.append(node)
        adjacent.setdefault(id(node), [])
        for child in node.children:
            adjacent.setdefault(id(child), []).append(node)
            adjacent[id(node)].append(child)
            stack.append(child)
    best = 0
    for start in nodes:
        dist = {id(start): 0}
        queue = deque([start])
        while queue:
            current = queue.popleft()
            for nxt in adjacent[id(current)]:
                if id(nxt) not in dist:
                    dist[id(nxt)] = dist[id(current)] + 1
                    queue.append(nxt)
        best = max(best, max(dist.values()))
    return best

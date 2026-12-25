def diameter(root):
    nodes = []
    adjacent = {id(root): []}
    stack = [root]
    while stack:
        node = stack.pop()
        nodes.append(node)
        for child in node.children:
            adjacent[id(child)] = [node]
            adjacent[id(node)].append(child)
            stack.append(child)
    best = 0
    for start in nodes:
        dist = {id(start): 0}
        queue = [start]
        # The queue grows while it is read, so nearer nodes always come first.
        for current in queue:
            fresh = [nxt for nxt in adjacent[id(current)] if id(nxt) not in dist]
            dist.update((id(nxt), dist[id(current)] + 1) for nxt in fresh)
            queue.extend(fresh)
        # far: the edges from start to the node farthest from it.
        far = max(dist.values())
        best = max(best, far)
    return best

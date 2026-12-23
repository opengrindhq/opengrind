def path_to_node(levels, x):
    # Wrong on purpose: records every node it enters and never removes the ones that lead nowhere.
    kids = {}
    queue = [levels[0]]
    head = 0
    idx = 1
    while head < len(queue):
        node = queue[head]
        head += 1
        pair = (levels[idx], levels[idx + 1])
        idx += 2
        kids[node] = [c for c in pair if c != -1]
        queue.extend(kids[node])
    path = []

    def dfs(node):
        path.append(node)
        children = kids[node]
        if node == x:
            return True
        for c in children:
            if dfs(c):
                return True
        return False

    dfs(levels[0])
    return path

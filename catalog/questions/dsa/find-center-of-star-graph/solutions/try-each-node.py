def find_center(edges):
    n = len(edges) + 1
    for node in range(1, n + 1):
        touching = 0
        for u, v in edges:
            if u == node or v == node:
                touching += 1
        if touching == n - 1:
            return node
    return -1

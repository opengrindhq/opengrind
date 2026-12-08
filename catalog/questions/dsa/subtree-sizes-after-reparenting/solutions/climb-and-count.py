def find_subtree_sizes(parent: list[int], s: str) -> list[int]:
    n = len(parent)
    # Find each node's new parent by climbing its original ancestors.
    new_parent = [-1] * n
    for x in range(1, n):
        y = parent[x]
        while y != -1 and s[y] != s[x]:
            y = parent[y]
        new_parent[x] = y if y != -1 else parent[x]

    # Every node adds one to itself and to each of its final ancestors.
    size = [0] * n
    for v in range(n):
        u = v
        while u != -1:
            size[u] += 1
            u = new_parent[u]
    return size

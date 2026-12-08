def count_nodes(n: int, edges: list[list[int]]) -> int:
    # Wrong on purpose: the first number of each pair is taken as the parent.
    children = [0] * n
    parent = [-1] * n
    for a, b in edges:
        children[a] += 1
        parent[b] = a
    count = 0
    for v in range(n):
        if parent[v] != -1 and children[v] > children[parent[v]]:
            count += 1
    return count

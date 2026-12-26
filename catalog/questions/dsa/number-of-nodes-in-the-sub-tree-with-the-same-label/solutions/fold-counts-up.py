def count_sub_trees(n: int, edges: list[list[int]], labels: str) -> list[int]:
    neighbours = [[] for _ in range(n)]
    for a, b in edges:
        neighbours[a].append(b)
        neighbours[b].append(a)

    # Walk the tree from node 0, recording each node's parent and the order nodes are visited.
    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    order = []
    stack = [0]
    while stack:
        node = stack.pop()
        order.append(node)
        for nxt in neighbours[node]:
            if not seen[nxt]:
                seen[nxt] = True
                parent[nxt] = node
                stack.append(nxt)

    # A node is visited before its children, so going backwards finishes every child first.
    counts = [[0] * 26 for _ in range(n)]
    answer = [0] * n
    for node in reversed(order):
        letter = ord(labels[node]) - ord("a")
        counts[node][letter] += 1
        answer[node] = counts[node][letter]
        if parent[node] != -1:
            above = parent[node]
            counts[above] = [had + more for had, more in zip(counts[above], counts[node])]
    return answer

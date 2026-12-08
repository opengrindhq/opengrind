def count_sub_trees(n: int, edges: list[list[int]], labels: str) -> list[int]:
    neighbours = [[] for _ in range(n)]
    for a, b in edges:
        neighbours[a].append(b)
        neighbours[b].append(a)

    # Parent of each node when the tree is rooted at node 0.
    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    stack = [0]
    while stack:
        node = stack.pop()
        for nxt in neighbours[node]:
            if not seen[nxt]:
                seen[nxt] = True
                parent[nxt] = node
                stack.append(nxt)

    answer = []
    for root in range(n):
        # Walk down from each node, never back up through its parent, and count matching letters.
        count = 0
        stack = [root]
        while stack:
            node = stack.pop()
            if labels[node] == labels[root]:
                count += 1
            for nxt in neighbours[node]:
                if nxt != parent[node]:
                    stack.append(nxt)
        answer.append(count)
    return answer

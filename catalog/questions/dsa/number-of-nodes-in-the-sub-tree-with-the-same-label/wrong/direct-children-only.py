def count_sub_trees(n: int, edges: list[list[int]], labels: str) -> list[int]:
    # Wrong on purpose: only direct children with the same letter are counted, not the whole subtree.
    neighbours = [[] for _ in range(n)]
    for a, b in edges:
        neighbours[a].append(b)
        neighbours[b].append(a)
    parent = [-1] * n
    seen = [False] * n
    seen[0] = True
    order = [0]
    for node in order:
        for nxt in neighbours[node]:
            if not seen[nxt]:
                seen[nxt] = True
                parent[nxt] = node
                order.append(nxt)
    answer = [1] * n
    for node in order[1:]:
        if labels[node] == labels[parent[node]]:
            answer[parent[node]] += 1
    return answer

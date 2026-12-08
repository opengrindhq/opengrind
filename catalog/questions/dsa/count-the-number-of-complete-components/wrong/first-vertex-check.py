def count_complete_components(n: int, edges: list[list[int]]) -> int:
    # Wrong on purpose: a group counts as complete when its lowest-numbered vertex is linked to all the others.
    adjacency = [set() for _ in range(n)]
    for a, b in edges:
        adjacency[a].add(b)
        adjacency[b].add(a)
    seen = [False] * n
    complete = 0
    for start in range(n):
        if seen[start]:
            continue
        group = []
        stack = [start]
        seen[start] = True
        while stack:
            v = stack.pop()
            group.append(v)
            for w in adjacency[v]:
                if not seen[w]:
                    seen[w] = True
                    stack.append(w)
        if len(adjacency[min(group)]) == len(group) - 1:
            complete += 1
    return complete

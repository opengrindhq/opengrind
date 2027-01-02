def delete_subtree(parents: list[int], target: int) -> list[int]:
    n = len(parents)
    children = [[] for _ in range(n)]
    for i in range(n):
        parent = parents[i]
        if parent != -1:
            children[parent].append(i)
    removed = [False] * n
    stack = [target]
    while stack:
        node = stack.pop()
        removed[node] = True
        below = children[node]
        stack.extend(below)
    kept = []
    for i in range(n):
        if not removed[i]:
            kept.append(i)
    return kept

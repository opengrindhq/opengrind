def delete_subtree(parents: list[int], target: int) -> list[int]:
    n = len(parents)
    children = [[] for _ in range(n)]
    for i, p in enumerate(parents):
        if p != -1:
            children[p].append(i)
    removed = [False] * n
    stack = [target]
    while stack:
        node = stack.pop()
        removed[node] = True
        stack.extend(children[node])
    return [i for i in range(n) if not removed[i]]

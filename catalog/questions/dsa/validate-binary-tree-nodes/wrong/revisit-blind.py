def validate_binary_tree_nodes(n: int, left_child: list[int], right_child: list[int]) -> bool:
    # Wrong on purpose: finds the one root and counts the nodes it reaches, but skips repeats silently.
    parents = [0] * n
    for child in left_child + right_child:
        if child != -1:
            parents[child] += 1
    roots = [i for i in range(n) if parents[i] == 0]
    if len(roots) != 1:
        return False
    seen = set()
    stack = [roots[0]]
    while stack:
        node = stack.pop()
        if node in seen:
            continue
        seen.add(node)
        for child in (left_child[node], right_child[node]):
            if child != -1:
                stack.append(child)
    return len(seen) == n

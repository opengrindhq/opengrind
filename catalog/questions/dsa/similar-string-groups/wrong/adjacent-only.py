def num_similar_groups(strs: list[str]) -> int:
    # Wrong on purpose: only each word and the next word in the list are compared, so friends
    # that sit apart in the list are never joined.
    def friends(a: str, b: str) -> bool:
        differing = [k for k in range(len(a)) if a[k] != b[k]]
        return len(differing) in (0, 2)

    n = len(strs)
    parent = list(range(n))

    def find(x: int) -> int:
        while parent[x] != x:
            x = parent[x]
        return x

    groups = n
    for i in range(n - 1):
        if friends(strs[i], strs[i + 1]):
            a, b = find(i), find(i + 1)
            if a != b:
                parent[a] = b
                groups -= 1
    return groups

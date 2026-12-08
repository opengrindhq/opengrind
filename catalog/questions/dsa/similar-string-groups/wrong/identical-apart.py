def num_similar_groups(strs: list[str]) -> int:
    # Wrong on purpose: two copies of the same word are not counted as friends.
    n = len(strs)
    parent = list(range(n))

    def find(x: int) -> int:
        while parent[x] != x:
            x = parent[x]
        return x

    groups = n
    for i in range(n):
        for j in range(i + 1, n):
            if strs[i] == strs[j]:
                continue
            differing = [k for k in range(len(strs[i])) if strs[i][k] != strs[j][k]]
            if len(differing) == 2:
                a, b = find(i), find(j)
                if a != b:
                    parent[a] = b
                    groups -= 1
    return groups

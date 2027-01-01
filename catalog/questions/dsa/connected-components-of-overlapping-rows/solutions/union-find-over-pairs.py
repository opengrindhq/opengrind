def number_of_components(properties: list[list[int]], k: int) -> int:
    n = len(properties)
    distinct = [set(row) for row in properties]  # a repeated value is kept once
    parent = list(range(n))

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]  # shorten the path as we go
            x = parent[x]
        return x

    groups = n
    for i in range(n - 1):
        for j in range(i + 1, n):
            shared = distinct[i] & distinct[j]
            overlap = len(shared)
            if overlap >= k:
                root_i, root_j = find(i), find(j)
                if root_i != root_j:
                    parent[root_i] = root_j
                    groups -= 1
    return groups

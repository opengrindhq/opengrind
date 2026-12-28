def are_connected(n: int, threshold: int, queries: list[list[int]]) -> list[bool]:
    # parent[x] == x marks a root, the city that stands for its group.
    parent = list(range(n + 1))

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    # Join each usable divisor z to its multiples: 2z, 3z, and so on up to n.
    for z in range(threshold + 1, n + 1):
        for m in range(2 * z, n + 1, z):
            root_m, root_z = find(m), find(z)
            parent[root_m] = root_z

    answer = []
    for a, b in queries:
        root_a, root_b = find(a), find(b)
        answer.append(root_a == root_b)
    return answer

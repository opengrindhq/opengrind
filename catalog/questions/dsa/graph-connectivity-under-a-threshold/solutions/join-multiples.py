def are_connected(n: int, threshold: int, queries: list[list[int]]) -> list[bool]:
    parent = list(range(n + 1))

    def find(x: int) -> int:
        while parent[x] != x:
            parent[x] = parent[parent[x]]
            x = parent[x]
        return x

    for z in range(threshold + 1, n + 1):
        for multiple in range(2 * z, n + 1, z):
            parent[find(multiple)] = find(z)

    return [find(a) == find(b) for a, b in queries]

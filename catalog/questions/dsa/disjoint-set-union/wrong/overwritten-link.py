class DisjointSet:
    def __init__(self, n: int):
        self.parent = list(range(n))

    def _root(self, x: int) -> int:
        while self.parent[x] != x:
            x = self.parent[x]
        return x

    def union_by_rank(self, u: int, v: int) -> None:
        self.parent[u] = v

    def union_by_size(self, u: int, v: int) -> None:
        self.parent[u] = v

    def find(self, u: int, v: int) -> bool:
        return self._root(u) == self._root(v)

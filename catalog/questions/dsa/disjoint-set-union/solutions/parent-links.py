class DisjointSet:
    def __init__(self, n: int):
        self.parent = list(range(n))
        self.rank = [0] * n
        self.size = [1] * n

    def _root(self, x: int) -> int:
        while self.parent[x] != x:
            self.parent[x] = self.parent[self.parent[x]]
            x = self.parent[x]
        return x

    def union_by_rank(self, u: int, v: int) -> None:
        ru, rv = self._root(u), self._root(v)
        if ru == rv:
            return
        if self.rank[ru] < self.rank[rv]:
            ru, rv = rv, ru
        self.parent[rv] = ru
        self.size[ru] += self.size[rv]
        if self.rank[ru] == self.rank[rv]:
            self.rank[ru] += 1

    def union_by_size(self, u: int, v: int) -> None:
        ru, rv = self._root(u), self._root(v)
        if ru == rv:
            return
        if self.size[ru] < self.size[rv]:
            ru, rv = rv, ru
        self.parent[rv] = ru
        self.size[ru] += self.size[rv]
        if self.rank[ru] == self.rank[rv]:
            self.rank[ru] += 1

    def find(self, u: int, v: int) -> bool:
        ru, rv = self._root(u), self._root(v)
        return ru == rv

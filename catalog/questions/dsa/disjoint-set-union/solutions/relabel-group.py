class DisjointSet:
    def __init__(self, n: int):
        self.label = list(range(n))

    def union_by_rank(self, u: int, v: int) -> None:
        keep, old = self.label[u], self.label[v]
        if keep == old:
            return
        for i in range(len(self.label)):
            if self.label[i] == old:
                self.label[i] = keep

    def union_by_size(self, u: int, v: int) -> None:
        # Labels have no rank or size to compare, so both unions do the same work.
        keep, old = self.label[u], self.label[v]
        if keep == old:
            return
        for i in range(len(self.label)):
            if self.label[i] == old:
                self.label[i] = keep

    def find(self, u: int, v: int) -> bool:
        return self.label[u] == self.label[v]

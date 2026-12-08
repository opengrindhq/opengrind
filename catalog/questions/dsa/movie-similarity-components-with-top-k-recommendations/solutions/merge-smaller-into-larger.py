import heapq


class RecommendationIndex:
    def __init__(self, ratings: list[int]):
        self.parent = list(range(len(ratings)))
        # Each group keeps a heap of (-rating, movie); its best candidate sits at the top.
        self.heaps = [[(-rating, movie)] for movie, rating in enumerate(ratings)]

    def _find(self, x: int) -> int:
        while self.parent[x] != x:
            self.parent[x] = self.parent[self.parent[x]]
            x = self.parent[x]
        return x

    def add_similarity(self, a: int, b: int) -> bool:
        ra, rb = self._find(a), self._find(b)
        if ra == rb:
            return False
        if len(self.heaps[ra]) < len(self.heaps[rb]):
            ra, rb = rb, ra
        for item in self.heaps[rb]:
            heapq.heappush(self.heaps[ra], item)
        self.heaps[rb] = []
        self.parent[rb] = ra
        return True

    def recommend(self, movie: int, k: int) -> list[int]:
        heap = self.heaps[self._find(movie)]
        taken = []
        result = []
        while heap and len(result) < k:
            item = heapq.heappop(heap)
            taken.append(item)
            if item[1] != movie:
                result.append(item[1])
        # Put the popped candidates back so later queries see the whole group.
        for item in taken:
            heapq.heappush(heap, item)
        return result

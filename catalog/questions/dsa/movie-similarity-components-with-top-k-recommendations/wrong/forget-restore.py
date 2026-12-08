import heapq


class RecommendationIndex:
    def __init__(self, ratings: list[int]):
        self.parent = list(range(len(ratings)))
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
        # Wrong on purpose: the popped candidates are never put back into the group's heap.
        heap = self.heaps[self._find(movie)]
        result = []
        while heap and len(result) < k:
            item = heapq.heappop(heap)
            if item[1] != movie:
                result.append(item[1])
        return result

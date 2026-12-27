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
        large, small = self._find(a), self._find(b)
        if large == small:
            return False
        if len(self.heaps[large]) < len(self.heaps[small]):
            large, small = small, large
        for key, moved in self.heaps[small]:
            heapq.heappush(self.heaps[large], (key, moved))
        self.heaps[small] = []
        self.parent[small] = large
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

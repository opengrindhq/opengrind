import heapq


class _Worst:
    # Orders places so that the one ranked lower is the smaller one.
    __slots__ = ("name", "score")

    def __init__(self, name: str, score: int):
        self.name = name
        self.score = score

    def __lt__(self, other: "_Worst") -> bool:
        if self.score != other.score:
            return self.score < other.score
        return self.name > other.name


class _Best:
    # Flips the order, so the best place is the smallest one.
    __slots__ = ("item",)

    def __init__(self, item: _Worst):
        self.item = item

    def __lt__(self, other: "_Best") -> bool:
        return other.item < self.item


class SORTracker:
    def __init__(self):
        # top holds the best k places after k queries, with the worst of them on top.
        # rest holds every other place, with the best of them on top.
        self.top = []
        self.rest = []

    def add(self, name: str, score: int) -> None:
        # The new place joins the best side, and the worst place there crosses to the rest.
        heapq.heappush(self.top, _Worst(name, score))
        moved = heapq.heappop(self.top)
        heapq.heappush(self.rest, _Best(moved))

    def get(self) -> str:
        # The best of the rest crosses to the best side, which now ends at the position asked for.
        best = heapq.heappop(self.rest).item
        heapq.heappush(self.top, best)
        return self.top[0].name

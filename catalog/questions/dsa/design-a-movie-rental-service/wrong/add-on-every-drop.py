import heapq


class MovieRentingSystem:
    # Wrong on purpose: every rent and drop adds an entry, even when the copy's old entry is still in that heap.
    def __init__(self, n: int, entries: list[list[int]]):
        self.price: dict[tuple[int, int], int] = {}
        self.rented: set[tuple[int, int]] = set()
        self.available: dict[int, list[tuple[int, int]]] = {}
        for shop, movie, price in entries:
            self.price[(shop, movie)] = price
            self.available.setdefault(movie, []).append((price, shop))
        for heap in self.available.values():
            heapq.heapify(heap)
        self.rented_heap: list[tuple[int, int, int]] = []

    def search(self, movie: int) -> list[int]:
        heap = self.available.get(movie, [])
        found = []
        while heap and len(found) < 5:
            price, shop = heapq.heappop(heap)
            if (shop, movie) not in self.rented:
                found.append((price, shop))
        for item in found:
            heapq.heappush(heap, item)
        return [shop for _, shop in found]

    def rent(self, shop: int, movie: int) -> None:
        self.rented.add((shop, movie))
        heapq.heappush(self.rented_heap, (self.price[(shop, movie)], shop, movie))

    def drop(self, shop: int, movie: int) -> None:
        self.rented.discard((shop, movie))
        entry = (self.price[(shop, movie)], shop)
        heapq.heappush(self.available[movie], entry)

    def report(self) -> list[list[int]]:
        heap = self.rented_heap
        found = []
        while heap and len(found) < 5:
            price, shop, movie = heapq.heappop(heap)
            if (shop, movie) in self.rented:
                found.append((price, shop, movie))
        for item in found:
            heapq.heappush(heap, item)
        return [[shop, movie] for _, shop, movie in found]

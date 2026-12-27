import heapq


class MovieRentingSystem:
    def __init__(self, n: int, entries: list[list[int]]):
        self.price: dict[tuple[int, int], int] = {}
        self.rented: set[tuple[int, int]] = set()
        # Free copies per movie, as (price, shop). An entry may be stale: its copy might be rented.
        self.available: dict[int, list[tuple[int, int]]] = {}
        self.in_available: set[tuple[int, int]] = set()
        for shop, movie, price in entries:
            self.price[(shop, movie)] = price
            self.available.setdefault(movie, []).append((price, shop))
            self.in_available.add((shop, movie))
        for heap in self.available.values():
            heapq.heapify(heap)
        # Rented copies, as (price, shop, movie). Stale entries are dropped when they reach the top.
        self.rented_heap: list[tuple[int, int, int]] = []
        self.in_rented: set[tuple[int, int]] = set()

    def search(self, movie: int) -> list[int]:
        heap = self.available.get(movie, [])
        found = []
        while heap and len(found) < 5:
            price, shop = heapq.heappop(heap)
            is_rented = (shop, movie) in self.rented
            if is_rented:
                self.in_available.discard((shop, movie))
                continue
            found.append((price, shop))
        for item in found:  # still free, so they go back
            heapq.heappush(heap, item)
        return [shop for _, shop in found]

    def rent(self, shop: int, movie: int) -> None:
        key = (shop, movie)
        self.rented.add(key)
        if key not in self.in_rented:
            self.in_rented.add(key)
            heapq.heappush(self.rented_heap, (self.price[key], shop, movie))

    def drop(self, shop: int, movie: int) -> None:
        key = (shop, movie)
        self.rented.discard(key)
        # If no search threw the old entry away, it is still waiting and is correct again.
        if key not in self.in_available:
            self.in_available.add(key)
            heapq.heappush(self.available[movie], (self.price[key], shop))

    def report(self) -> list[list[int]]:
        heap = self.rented_heap
        found = []
        while heap and len(found) < 5:
            price, shop, movie = heapq.heappop(heap)
            is_free = (shop, movie) not in self.rented
            if is_free:
                self.in_rented.discard((shop, movie))
                continue
            found.append((price, shop, movie))
        for item in found:
            heapq.heappush(heap, item)
        return [[shop, movie] for _, shop, movie in found]

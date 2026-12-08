import heapq


class FoodRatings:
    def __init__(self, foods, cuisines, ratings):
        self.rating = {}
        self.cuisine_of = {}
        self.heaps = {}  # cuisine -> entries (-rating, name), best entry on top
        for food, cuisine, rating in zip(foods, cuisines, ratings):
            self.rating[food] = rating
            self.cuisine_of[food] = cuisine
            self.heaps.setdefault(cuisine, []).append((-rating, food))
        for heap in self.heaps.values():
            heapq.heapify(heap)

    def change_rating(self, food, new_rating):
        self.rating[food] = new_rating
        heapq.heappush(self.heaps[self.cuisine_of[food]], (-new_rating, food))

    def highest_rated(self, cuisine):
        heap = self.heaps[cuisine]
        # An entry is out of date once its food has been rated differently since the entry was pushed.
        while -heap[0][0] != self.rating[heap[0][1]]:
            heapq.heappop(heap)
        return heap[0][1]

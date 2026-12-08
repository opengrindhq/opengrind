import heapq


class FoodRatings:
    # Wrong on purpose: a tie goes to the food that was pushed first, not to the smaller name.
    def __init__(self, foods, cuisines, ratings):
        self.rating = {}
        self.cuisine_of = {}
        self.heaps = {}
        self.arrivals = 0
        for food, cuisine, rating in zip(foods, cuisines, ratings):
            self.cuisine_of[food] = cuisine
            self.add_entry(food, rating)

    def add_entry(self, food, rating):
        self.rating[food] = rating
        self.arrivals += 1
        heap = self.heaps.setdefault(self.cuisine_of[food], [])
        heapq.heappush(heap, (-rating, self.arrivals, food))

    def change_rating(self, food, new_rating):
        self.add_entry(food, new_rating)

    def highest_rated(self, cuisine):
        heap = self.heaps[cuisine]
        while -heap[0][0] != self.rating[heap[0][2]]:
            heapq.heappop(heap)
        return heap[0][2]

import heapq


class FoodRatings:
    # Wrong on purpose: a changed food gets a new entry, but the old entry is never checked.
    def __init__(self, foods, cuisines, ratings):
        self.cuisine_of = dict(zip(foods, cuisines))
        self.heaps = {}
        for food, cuisine, rating in zip(foods, cuisines, ratings):
            self.heaps.setdefault(cuisine, []).append((-rating, food))
        for heap in self.heaps.values():
            heapq.heapify(heap)

    def change_rating(self, food, new_rating):
        heapq.heappush(self.heaps[self.cuisine_of[food]], (-new_rating, food))

    def highest_rated(self, cuisine):
        return self.heaps[cuisine][0][1]

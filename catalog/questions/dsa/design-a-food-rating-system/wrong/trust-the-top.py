import heapq


class Entry:
    def __init__(self, rating, name):
        self.rating = rating
        self.name = name

    def __lt__(self, other):
        # The better entry goes first: higher rating, then the smaller name.
        if self.rating != other.rating:
            return self.rating > other.rating
        return self.name < other.name


class FoodRatings:
    # Wrong on purpose: a changed food gets a new entry, but the old entry is never checked.
    def __init__(self, foods, cuisines, ratings):
        self.cuisine_of = {}
        self.heaps = {}
        for food, cuisine, rating in zip(foods, cuisines, ratings):
            self.cuisine_of[food] = cuisine
            self.heaps.setdefault(cuisine, []).append(Entry(rating, food))
        for heap in self.heaps.values():
            heapq.heapify(heap)

    def change_rating(self, food, new_rating):
        heapq.heappush(self.heaps[self.cuisine_of[food]], Entry(new_rating, food))

    def highest_rated(self, cuisine):
        top = self.heaps[cuisine][0]
        return top.name

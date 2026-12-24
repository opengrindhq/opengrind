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
    def __init__(self, foods, cuisines, ratings):
        self.rating = {}      # food -> its rating now, always up to date
        self.cuisine_of = {}  # food -> its cuisine
        self.heaps = {}       # cuisine -> a heap of entries, best one at the front; some may be out of date
        for food, cuisine, rating in zip(foods, cuisines, ratings):
            self.rating[food] = rating
            self.cuisine_of[food] = cuisine
            self.heaps.setdefault(cuisine, []).append(Entry(rating, food))
        for heap in self.heaps.values():
            heapq.heapify(heap)

    def change_rating(self, food, new_rating):
        self.rating[food] = new_rating
        heapq.heappush(self.heaps[self.cuisine_of[food]], Entry(new_rating, food))

    def highest_rated(self, cuisine):
        heap = self.heaps[cuisine]
        top = heap[0]
        now = self.rating[top.name]
        # An entry is out of date when its food has a different rating now.
        while top.rating != now:
            heapq.heappop(heap)
            top = heap[0]
            now = self.rating[top.name]
        return top.name

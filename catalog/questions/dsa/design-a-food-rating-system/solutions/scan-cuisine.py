class FoodRatings:
    def __init__(self, foods, cuisines, ratings):
        self.rating = {}
        self.foods_in = {}
        for food, cuisine, rating in zip(foods, cuisines, ratings):
            self.rating[food] = rating
            self.foods_in.setdefault(cuisine, []).append(food)

    def change_rating(self, food, new_rating):
        self.rating[food] = new_rating

    def highest_rated(self, cuisine):
        best = None
        for food in self.foods_in[cuisine]:
            if best is None:
                best = food
                continue
            r, b = self.rating[food], self.rating[best]
            if r > b or (r == b and food < best):
                best = food
        return best

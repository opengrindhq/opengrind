Build a rating book for a food guide. Each food has a name, a cuisine and a rating. The book starts with a list of foods, and it must support changing a rating and asking for the best food in a cuisine.

Implement the class `FoodRatings`:

- `FoodRatings(foods, cuisines, ratings)` sets up the book. The three lists have the same length. `foods[i]` is the name of a food, `cuisines[i]` is the cuisine it belongs to, and `ratings[i]` is its starting rating.
- `change_rating(food, new_rating)` sets the rating of the food named `food` to `new_rating`. A food keeps its cuisine.
- `highest_rated(cuisine)` returns the name of the food in `cuisine` with the highest rating right now. If several foods share the highest rating, return the one whose name comes first in dictionary order. A name comes first if it is a prefix of the other, or if, at the first letter where they differ, it comes earlier in the alphabet.

## Constraints

- `1 <= n <= 2 * 10^4`, where `n` is the number of foods.
- Each food name and each cuisine is 1 to 10 lowercase English letters.
- All food names are different.
- `1 <= ratings[i] <= 10^8` and `1 <= new_rating <= 10^8`.
- `food` in `change_rating` is always a food in the book. `cuisine` in `highest_rated` always has at least one food.
- At most `2 * 10^4` calls to `change_rating` and `highest_rated` in total.

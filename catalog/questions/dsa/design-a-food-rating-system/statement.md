A food guide keeps a rating for every dish. Each food has a name, a cuisine and a rating. Ratings change over time, and readers ask for the best food in a cuisine.

Implement the class `FoodRatings`:

- `FoodRatings(foods, cuisines, ratings)` starts the guide. The three lists have the same length: `foods[i]` belongs to `cuisines[i]` and starts with the rating `ratings[i]`.
- `change_rating(food, new_rating)` sets the rating of `food` to `new_rating`. The food keeps its cuisine. The new rating may be higher, lower or the same.
- `highest_rated(cuisine)` returns the name of the food in `cuisine` with the highest rating right now. If several share that rating, return the name that comes first in dictionary order. So `"fig"` comes before `"mango"`, and `"a"` before `"ab"`.

The picture shows the first example: the foods, and the calls made on them.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 2 * 10^4`, where `n` is the number of foods.
- Each food name and each cuisine is 1 to 10 lowercase English letters.
- All food names are different.
- `1 <= ratings[i] <= 10^8` and `1 <= new_rating <= 10^8`.
- Every `food` and `cuisine` passed to a call was in the starting lists.
- At most `2 * 10^4` calls in total to `change_rating` and `highest_rated`.

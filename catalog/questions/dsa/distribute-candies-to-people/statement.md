You have a pile of candies and a row of `num_people` people, numbered from 0 at the front of the row. You hand the candies out in gifts.

The first gift is 1 candy, given to person 0. The next gift is 2 candies, given to person 1, and so on down the row. Each gift is one candy bigger than the gift before it. When you reach the end of the row, go back to person 0 and carry on, with the gifts still growing by one each time.

If the next gift is bigger than the candies left, give that person whatever is left, and stop.

Return a list with one entry per person: how many candies that person received in total. The entries add up to the number of candies you started with.

## Constraints

- `1 <= candies <= 10^9`
- `1 <= num_people <= 1000`

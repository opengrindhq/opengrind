You have a pile of `candies` candies and a row of `num_people` people, numbered from 0 at the front of the row. You hand the candies out in gifts.

The first gift is 1 candy, given to person 0. The next gift is 2 candies, given to person 1, and so on down the row. Each gift is one candy bigger than the gift before it. When you reach the end of the row, go back to person 0 and carry on, with the gifts still growing by one each time.

Stop when the pile is empty. If the next gift is bigger than the candies left, that person gets whatever is left.

<figure data-figure="question"></figure>

Return a list with one entry per person, in order: how many candies that person got in total. A person who got no gift has 0.

## Constraints

- `1 <= candies <= 10^9`
- `1 <= num_people <= 1000`

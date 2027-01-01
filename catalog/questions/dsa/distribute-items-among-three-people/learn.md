## Pattern

Count everything, then take away what breaks the rule. This is called complementary counting.

## Key insight

The splits that break the rule are few and have a simple shape. Either two people hold the same count, more than a third of the items each, or all three are equal.

## Questions that lead there

1. Show `question`. Why does the last row not count?
2. Once persons 1 and 2 have their counts, how much choice is left for person 3?
3. How would you count the splits with no cleverness at all? Show `every-split`, then step through it.
4. How many cells is that for a million items? Were most of them kept or crossed out?
5. How many splits are there in all, if you ignore the rule about the top? Add up the rows of the triangle.
6. Now look for the splits to remove. If all three shares are different, can the top be shared?
7. So say two people hold the same count. What does the third get? Show `remove-ties`, then step through it.
8. At each step, who is ahead? How many splits go, and why three in one case and one in the other?
9. How large can the pair's count be before the third gets nothing?
10. Which pairs lost three splits? Could you count them without a loop? Where do they start and end?

## Traps

- **Forgetting the equal split.** Ask: "With 9 items, who is ahead in 3, 3, 3?" Let them run `nine-items`.
- **Starting the tied counts at a third of the items.** With 9 items that treats 3, 3, 3 as a tie between two and removes it three extra times. Let them run `nine-items` again.
- **Removing one split for each tied count.** Any of the three people can be the one with less. Let them run `example-2`, where 3, 3, 1 has three orders.
- **A 32-bit product in C++ or Java.** Ask how large the product in the total gets for a million items. Let them run `max-plain`.

## Prerequisites

- The sum 1 + 2 + ... + k.
- Division that rounds down, and the remainder.

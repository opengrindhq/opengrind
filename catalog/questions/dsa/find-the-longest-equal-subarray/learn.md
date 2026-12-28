## Pattern

A sliding window for each value, moved over the list of indexes where that value stands.

## Key insight

A useful stretch starts and ends on the value it keeps. Its deletions are its length minus how many of that value it holds. So two indexes and a count say whether it fits, without looking at the numbers in between.

## Questions that lead there

1. Show `question`. With one deletion, which number would you take out, and how many 2s then stand side by side?
2. Say you start at one index and keep the number there. Which numbers must go as you walk right? When do you stop?
3. Show `every-start` and step through it. Why is the rest of a row crossed out after its red cell?
4. In `every-start`, which 7s do starts 3, 4 and 5 walk over again? How much work is that for 100,000 equal numbers?
5. Show `one-value` up to the 7s. Could the best stretch of 7s start on a 5?
6. Go on to the count. The stretch runs from index 1 to 5 and holds four 7s. How many deletions is that? Did you need to look at index 2 to know?
7. So what do we need to store for each value?
8. Show `windows` and step through it. Before each step, ask whether the next stretch fits, and which end moves.
9. When the stretch from 0 to 6 fails, why can `left` leave index 0 and never come back?
10. How often can one index be passed by `right`, and by `left`? What is the total work over all the values?

## Traps

- **Returning the length of the stretch.** The deleted numbers are gone, so only the kept ones count. Ask how many numbers are left after the deletions. Let them run `spread-out-ones`.
- **Refusing a stretch that needs exactly k deletions.** Ask whether using the whole budget is allowed. Let them run `k-fills-the-gap`.
- **Carrying the left end from one value to the next.** Each value has its own list, so its window starts at the front. Let them run `example-4`.

## Prerequisites

- A hash map from a value to a list of indexes.
- Moving two indexes along a list in one direction.

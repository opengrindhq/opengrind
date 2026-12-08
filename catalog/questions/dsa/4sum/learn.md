## Pattern

Fix a value, then reduce to a smaller problem with two pointers that move inward on a sorted list. Two loops and one search make it three levels deep.

## Key insight

Sorting turns the search into one that can be steered. Fix the first two values, and the last two must add to a known number. On a sorted list, two pointers can find that pair, moving one end whenever the sum is off.

## Questions that lead there

1. Write four nested loops. How many groups does that check for 200 values?
2. If you fix two values, what must the other two add up to?
3. Once the list is sorted, what does moving the left pointer up do to the sum?
4. When the sum is too big, which pointer moves, and why?
5. After you find a group, why must the pointers skip repeated values?
6. Why must the outer loops skip repeated values as well?

## Traps

- **Repeated values.** Ask how many groups a list of six 1s contains. Let them run `all-ones-trap`.
- **Early exit.** Ask whether a negative value can bring a sum back down to a negative target. Let them run `negative-target-trap`.

## Prerequisites

- Sorting a list, and why sorted order helps a search.
- Two pointers that move inward on a sorted list.

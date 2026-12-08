## Pattern

Matching each value with its double, starting from the smallest value, so that every copy is used up exactly once.

## Key insight

The smallest value that is still unmatched cannot be the double of anything left. So it must be an original, and its double must be somewhere in the list. Once that pair is used, the choice is forced. Nothing else can be matched with those copies.

## Questions that lead there

1. Which value can never be the double of another value in the list?
2. If that value is an original, how many copies of its double must there be?
3. Does it matter which copy of the double you use?
4. What happens to the values that are the doubles you just used?
5. When do you know that no original exists?

## Traps

- **Taking the first half of the sorted list.** Ask whether the pairs really sit side by side after sorting. Let them run `halves-trap`.
- **Checking only that a double is present.** Ask what happens when the same value appears twice. Let them run `copies-trap`.

## Prerequisites

- Sorting a list and walking through it in order.
- Counting how many times each value appears.
- Using a dictionary to look up counts.

## Pattern

A hash map from each number to its position, then one pass that checks the positions only go forward.

## Key insight

Only numbers in both arrays can clash. If each of them sits after the one before it in `arr2`, it sits after all the earlier ones, so one comparison each is enough.

## Questions that lead there

1. Show `question`. How does `arr3` keep the order of `arr1`? And of `arr2`?
2. Which numbers could ever make an `arr3` impossible? Can a number in only one array do it?
3. `arr1` has 40 before 30, and `arr2` has 30 before 40. Why can't any `arr3` hold both arrays?
4. How would you look for such a pair with no cleverness at all? Show `every-pair`, then step through it.
5. How many pairs is that for 100,000 numbers?
6. Say the shared numbers so far go forward in `arr2`, and the next one sits after the last of them. What do you know about it and all the earlier ones?
7. So what is the one thing to remember as you walk `arr1`? Show `hops`, then step through it.
8. What does the walk look like when the answer is true? Show `all-forward`.
9. No clash was found. How would you write an `arr3` down? Show `fill-gaps`, one stage at a time.

## Traps

- **Comparing only the first and last shared numbers.** The middle can still be swapped. Let them run `middle-swap-trap`.
- **Comparing only numbers that stand next to each other in `arr1`.** A number that `arr2` doesn't hold may stand between two that clash. Let them run `end-swap-trap`.
- **Giving a missing number position 0.** It then looks like a step back. Let them run `interleaved-ok`.
- **Returning false when nothing is shared.** Ask what could go wrong if `arr2` simply follows `arr1`. Let them run `disjoint-blocks`.

## Prerequisites

- What a subsequence is.
- Looking up a number's position in a hash map.

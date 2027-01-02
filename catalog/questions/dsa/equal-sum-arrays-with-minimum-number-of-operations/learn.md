## Pattern

Greedy with counting: every change costs the same, so always make the one that closes the most, and count the sizes instead of sorting them.

## Key insight

One change can close only as much of the gap as its value has room to move. The biggest rooms added together are the most that any set of that size can close. Rooms run from 0 to 5, so six counters replace the search.

## Questions that lead there

1. Show `question`. What are the two sums, and how far apart are they?
2. Which array should grow, and which should shrink?
3. A value in the array that grows is 2. What is the most it can close? And a 5 in the array that shrinks?
4. What if we change the values in the order listed? Show `listed-order`, then step through it. Which change was poor value?
5. Every change costs one operation. So which value should go first? Show `scan`, then step through it.
6. Could any 2 changes have closed that gap of 12? How do you know?
7. What does looking at every value before each change cost, with 100,000 values in each array?
8. How many different rooms can a value have? So what could we keep in place of the list?
9. Show `count`, then step through it. Where is the biggest room left, at each step?
10. When is the answer -1?

## Traps

- **Changing values in the order listed.** Ask: "You spent a whole operation. How much of the gap did it close?" Let them run `order-trap`.
- **Not checking which sum is smaller.** Ask: "What is the gap if nums1 has the bigger sum?" Let them run `sixes-against-one`.
- **Changing only one of the arrays.** Ask: "Can the other array help too?" Let them run `small-side-pair`.
- **Returning the count when the changes run out.** Ask: "Is the gap closed when the loop ends?" Let them run `too-few-sixes`.

## Prerequisites

- Arrays and sums.
- Counting how often each small number appears.

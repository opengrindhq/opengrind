## Pattern

Greedy with counting: work out which indices must be paid, count which value crowds them, then add the cheapest extra indices that can help.

## Key insight

Every matching index is paid once, whatever we do. The only choice is which extra indices join in. They are needed only when one value fills more than half of the matches, and each one must hold that value in neither array.

## Questions that lead there

1. Show `question`. Which indices are wrong now, and what does one swap change?
2. How would you find the cheapest swaps with no cleverness at all? How many orders do ten different values have?
3. An index holds the same value in both arrays. Can it ever stay out of every swap? So what is the least we could pay?
4. Two matches hold different values. What does one swap between them do?
5. Show `through-zero` at its start. Three matches are left, all different. Who could be the third one's partner without adding to the cost? Then show the swaps one at a time.
6. What happens when you swap two matches that hold the same value?
7. Show `count-matches`, then step through it. Which pile is too big, and by how much?
8. A copy of 9 has to move to a new index. What must be true of that index in `nums1`? And in `nums2`?
9. If several indices can take a copy, which do you choose? Show `find-helpers`, then step through it.
10. What does it mean if you run out of indices? Show `no-room`, then step through it.
11. What if a helper is checked in one array only? Show `wrong-helper`, then step through it.

## Traps

- **Adding up the matches and stopping.** Ask what a swap between two equal values changes. Let them run `two-matches-need-helpers`.
- **Checking a helper only in the first array.** Ask what the moved value will stand above. Show the picture of the wrong helper, then let them run `helper-holds-target-in-nums2`.
- **Checking a helper only in the second array.** Ask what comes back if both sides of a swap hold the same value. Let them run `two-matches-need-helpers`.
- **Counting the crowded value over the whole first array.** Ask whether an index that already differs needs fixing. Let them run `one-swap-fixes-two`.
- **Paying one match twice when their number is odd.** Ask which index costs nothing to use. Let them run `small-random-a`.
- **Returning the cost so far when the helpers run out.** Let them run `no-room-to-move`.
- **A 32-bit total.** Ask how large the sum of 100,000 indices can be.

## Prerequisites

- Counting how often each value appears with a hash map.
- What a swap does to two positions of an array.

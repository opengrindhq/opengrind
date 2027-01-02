## Pattern

Counting with a hash map: one pass to count every value, then a second pass that answers each question with a few lookups.

## Key insight

Whether a number is lonely depends on three counts: its own, the one for the value below and the one for the value above. Count every value once and each of those is a single lookup.

## Questions that lead there

1. Show `question`. The 7 and the 6 are not side by side. Is the 7 lonely?
2. How would you check one number with no cleverness at all?
3. Show `scan-again`, then step through it. What does each full read find out?
4. How many comparisons is that for 100,000 numbers?
5. For the number 7, which three values do you need to know about?
6. If you could read the array only once, what would you write down?
7. Show `count-then-check`, then step through the first pass. After reading only the 7, can you say it is lonely?
8. Step through the second pass. How do you know a value is missing from the array?
9. The 3 has empty boxes on both sides. Why is it still out?
10. The 7 is crossed out. Why must its count stay when you check the 6?

## Traps

- **Forgetting repeats.** Ask: "What does a set remember about a value that appears twice?" Let them run `repeat-apart-trap`.
- **Looking only at the items next door.** Ask: "Where in the array could the 6 be?" Let them run `example-4`.
- **Checking one side only.** Ask: "You checked the value above. What about the one below?" Let them run `touching-run`.
- **Deciding while still counting.** Ask: "Could something later in the array change your mind?" Let them run `shuffled-mix`.
- **Deleting a value once it fails.** Ask: "Is the 7 still in the array?" Let them run `example-4`.

## Prerequisites

- Reading and updating a hash map by key.
- What a lookup costs, and why it beats scanning a list.

## Pattern

Group the positions by value, then use a prefix sum over each group: split the group at each position, and turn each side into a count and a sum.

## Key insight

Inside a group the positions are in increasing order. So the ones passed are smaller than `i`, and the ones ahead are larger. The passed side is its count times `i`, minus its sum. The side ahead is its sum, minus its count times `i`.

## Questions that lead there

1. Show `question`. Which positions count towards the first box of the answer?
2. How would you get every total with no cleverness? Show `every-pair`, then step through it.
3. How many reads is that for 100,000 positions? Which of them were never going to add anything?
4. How could we avoid reading positions with other values? Show `group-positions`, then step through it.
5. Why does each group come out in increasing order?
6. Show `two-blocks` and step to position 2. Which row stops short of i, and which runs past it?
7. Take the rows passed. If each one were i squares wide, how many squares is that? Which of them are not distance?
8. Now the rows ahead. You know their sum. What do you take away?
9. When we move to the next position in the group, what changes in the sum passed? How do we get the sum ahead without adding it up?
10. What does a value that appears once get, and why does the code need no special case?

## Traps

- **Only looking back.** Ask what the first 5 in 5, 9, 5 should get. Let them run `left-or-right`.
- **Adding i to the passed sum too early.** Ask which positions that sum should hold while i is measured. Let them run `example-2`.
- **Using the passed count for the side ahead.** Ask how many positions are ahead of the last one in its group. Let them run `left-or-right`.
- **Totals in 32 bits.** Ask how large the first total gets when every value is the same. Let them run `large-same-limit`.

## Prerequisites

- A hash map from a value to a list.
- Absolute difference as the distance between two positions.
- Adding up a list once and reusing the sum.

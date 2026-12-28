## Pattern

Counting in blocks. To find a position in a sorted list, count what comes before it in whole groups, without making the list.

## Key insight

Every rearrangement before `s` matches it up to some place, then has a smaller unused letter there. The letters left can follow in any order. So each place adds its number of smaller letters after it, times the orders of the letters left.

## Questions that lead there

1. Show `question`. What position does the string have, and how did you find it?
2. How would you do that for any string, with no cleverness at all? How long is the list for twelve letters?
3. If you knew how many rearrangements come before `s`, what would its position be?
4. How many ways can three letters be ordered? Show `ways-to-order`, then step through it.
5. Show `count-before` at its start. Which rearrangements come before `bdac` because of their first letter alone? How many is that?
6. Take the first step. Which cells are ruled out, and why?
7. Now the first letter is fixed as b. Which letters could stand in the second place and still come before `bdac`?
8. How many rearrangements does each of those lead? Take the second step.
9. What do the last two letters add? Step to the end. Why is the answer one more than the blue cells?
10. What if we counted smaller letters in the whole string? Show `used-letters`, then step through it.

## Traps

- **Counting letters already used.** Ask: "Can b stand in the second place if it is already in the first?" Let them run `bca-trap`: it gives 5, not 4.
- **Forgetting to add 1.** Ask how many rearrangements come before the very first one, and what its position is. Let them run `example-3`: it gives 0, not 1.
- **Wrong block size.** Ask how many letters are left once this place is filled. Counting this place as well gives 15 on `example-2`, not 6.
- **Making the whole list.** Ask how many rearrangements twelve letters have. Let them run `reverse-alphabet-row`: the string is the last of them all.

## Prerequisites

- Comparing letters and strings in dictionary order.
- A loop inside a loop.
- Factorials help, but the lesson builds them.

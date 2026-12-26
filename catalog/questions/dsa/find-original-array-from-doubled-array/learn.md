## Pattern

Greedy with sorted counts: work from the smallest value up, because the smallest number left has only one possible role.

## Key insight

The smallest number still unpaired can't be the double of anything, because its half would be smaller and nothing smaller is left. So it must be an original, and it takes one copy of its double. Zero is the exception: it is its own double, so zeros pair with each other.

## Questions that lead there

1. Show `question`. How many of these six numbers are originals?
2. Pick the 4. Could it be a double? Could it be an original? What would each need?
3. Now take the smallest number in the list. Which role can it have, and why not the other?
4. Which other number does it use up? Does it matter which copy of it you take?
5. Show `pair-up` and step once. Two squares stand above 2. Why is only one of them orange?
6. Step again. What is the other 2, and what does it need?
7. Before the next step: is any copy of 4 still blue? What should the code do there?
8. What is the double of zero? So how many originals do two zeros give?
9. Show `runs-short`, then step through it. How many 6s do the three 3s need? Could another pairing save this list?
10. Each copy is paired once. So what is the slowest part of the code?

## Traps

- **Splitting the sorted list in half.** Ask: "Does every double come after every original once the list is sorted?" Let them run `halves-trap`.
- **Giving one copy two roles.** Ask: "The 2 is the double of 1. Can it be an original as well?" Let them run `copies-trap`.
- **Checking that a double is there, not how many.** Ask: "Three 3s need partners. Is one 6 enough?" Let them run `too-few-doubles`.
- **Treating zero like any other value.** Ask: "Which copies pair with two zeros?" Let them run `two-zeros`.

## Prerequisites

- Counting how often each value occurs, with a hash map.
- Sorting a list of numbers.

## Pattern

Greedy by group: put elements that can do the same jobs in one group, then use up one for each target, in order.

## Key insight

Adding or subtracting value never changes how far an element sits above a multiple of value. So an element can only become targets in its own group, and only the group sizes matter.

## Questions that lead there

1. Show `question`. To get a MEX of 3, which numbers must be in the array?
2. Call 0, 1, 2 and so on the targets. How would you find an element for each one with no cleverness at all? What does that cost for 100,000 elements?
3. With value 3, which targets can 4 become? Which can it never become?
4. What about -1? And 2? What do those two have in common?
5. Show `join-groups`, then step through it. What do we still need to know about each element?
6. Which group does target 3 need, when value is 3? Which smaller target needs the same group?
7. Show `make-targets`, then step through it. Why does it stop at 3, when two elements are still unused?
8. Could a different choice of elements have made target 3 as well?
9. What happens when value is 1? Show `one-group`, then step through it.
10. Which group does -4 belong to, with value 3? What if we ignored its minus sign? Show `drop-sign`, then step through it.

## Traps

- **Dropping the minus sign.** Ask: "Add 3 to -4 until you reach a target. Which one is it?" Let them run `negative-trap`.
- **A negative group number.** In C++, Java and JavaScript, `-1 % 2` is -1. Ask: "Which group is that?" Let them run `negatives-only`.
- **Not using up an element.** One element can't make both 0 and 3. Ask: "Who makes 3, once 9 has become 0?" Let them run `example-1`, where the loop then never ends.
- **Stopping after one round of the groups.** When every group still has an element, the targets go on past value. Ask: "Who makes target 4, when value is 4?" Let them run `typical-mix`.

## Prerequisites

- Counting with an array.
- What is left when one integer is divided by another, for negative integers too.

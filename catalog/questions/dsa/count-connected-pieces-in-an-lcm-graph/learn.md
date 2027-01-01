## Pattern

Union-find where items are linked by something they share. Join each value to the first one that reached the same multiple, and never compare two values.

## Key insight

Two values have an edge exactly when they both divide some number up to the threshold. So walking each value's multiples finds every group without testing a single pair.

## Questions that lead there

1. Show `question`. Which value has no edge, and why can't it ever have one?
2. 8 and 3 have no edge. Why are they still in one group?
3. How would you find the groups with no cleverness? Show `every-pair`, then step through it.
4. How many pairs is that for 100,000 values?
5. What is the least common multiple of 4 and 6? Name a number that both of them divide.
6. Show `shared-multiple`, one stage at a time. What does a column with two marks tell you? What does no such column tell you?
7. So each value can mark its own multiples. What should happen when it reaches a number that is already marked?
8. Show `meet`, then step through it. Stop where 4 marks 12. Which two values are now linked without sharing a column?
9. Three values mark 12. Why is it enough for the later ones to join the first?
10. How do you store groups that keep merging? Show `roots`, then step through it. Ask why the root of 4 moves, and not only 4.
11. Every value up to the threshold could be in the list. Roughly how many marks is that?

## Traps

- **Testing the product instead of the least common multiple.** Ask for the smallest number that 4 and 6 both divide. Let them run `product-trap`.
- **Joining only when one value divides the other.** Ask whether 4 and 6 can share a multiple. Let them run `product-trap`.
- **Pointing the value instead of its root.** Ask what happens to 8 when only 4 moves. Let them run `example-4`.
- **Taking one off the count at every meeting.** Ask how often 6 meets 3 in the picture of the marks. Let them run `example-4`.
- **Leaving values above the threshold out of the count.** Ask what group such a value is in. Let them run `far-apart-values`.
- **Stopping just before the threshold.** Ask whether a least common multiple equal to the threshold counts. Let them run `product-trap`.

## Prerequisites

- Multiples, and the least common multiple of two numbers.
- Graphs, and what it means for two nodes to be connected.
- Groups kept with parents and roots.

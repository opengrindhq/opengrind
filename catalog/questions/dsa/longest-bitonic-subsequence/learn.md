## Pattern

Dynamic programming on a list, run from both ends: measure the longest rise ending at each element and the longest fall starting there, then join the two at the top.

## Key insight

Every bitonic sequence has one top. What comes before it is a rising run that ends there, and what comes after it is a falling run that starts there. The two sides don't affect each other, so each can be measured on its own. The top is counted in both, so take one off.

## Questions that lead there

1. Show `question`. Which elements would you keep, so they rise to one top and then fall? How many is that?
2. Does the sequence have to do both? Could it only rise, or only fall?
3. If you tried every way to keep or drop each element, how many ways are there for 1,000 elements?
4. Suppose someone tells you the top. What must be true of the elements kept before it, and of those kept after it? Does one side affect the other?
5. How long can a rising run be if it ends at a given element? Which elements could come just before it?
6. Show `rises`, then step through it. Before each step, ask which elements are green, and what the new rise will be. Why does the last element get 1?
7. Now the way down. Which elements could come just after a given one? Which end should you start from, so those are ready?
8. Show `falls`, then step through it. Before each step, ask what the new fall will be.
9. An element has a rise and a fall. Add them. What have you counted twice?
10. Show `tops`, then step through it. Before each step, ask for the length. Which top wins, and which elements make up that sequence?

## Traps

- **Measuring only the rises.** Ask whether a sequence that only falls is bitonic. Let them run `falling-run`.
- **Letting equal values follow each other.** Ask whether 2 then 2 is a step up. Show equal-values and step through it. Let them run `dup-peak`.
- **Counting the top twice.** Ask how two elements could make a sequence of three. Let them run `two-rising`.
- **Working out the falls from the left end.** Ask which falls an element needs, and whether they are ready yet. Let them run `example-1`.

## Prerequisites

- Arrays and nested loops.
- Subsequences: the kept elements stay in order but need not be neighbours.
- The longest rising run that ends at each element, from Longest Increasing Subsequence. It helps, but the lesson builds it again.

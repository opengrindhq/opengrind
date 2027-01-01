## Pattern

Fix the middle of a triple, multiply the counts on its two sides, and keep a running count by position in a Fenwick tree.

## Key insight

Walk the first array and mark the values already passed. In the second array, passed values before the middle are the left count. The places after the middle, minus the passed values there, are the right count. So only one count has to be looked up.

## Questions that lead there

1. Show `question`. Why are the blue values a good triplet? Can you find another one?
2. How many sets of three are there for 100,000 values? Which one of the three values would you fix first?
3. Fix the middle. Which values can go on its left, and which on its right? Show `each-middle`, then step through it.
4. Why do we multiply the two counts? What about a value with no colour?
5. What does that cost, and which part repeats?
6. Walk `nums1` from the left and turn each passed value grey. What does grey in `nums2` tell you? Show `one-walk` at its start.
7. Step through it. How do you get the white count after the middle from the grey count before it?
8. So what is the one thing we still have to count quickly?
9. Show `blocks`. Which blocks add up to the places before place 3? Which go up when place 1 is passed?
10. Show `count-with-blocks`, then step through it. Where does each left count come from?

## Traps

- **Counting the right side in the second array only.** Ask: "Is every value after the middle in the second array also after it in the first?" Let them run `trap-second-array-only`: it gives 12, not 1.
- **Mixing up a value and its position.** Reading the second array at index i gives a value, not the place of one. Let them run `middle-heavy-five` with that value used as the place: it gives 10, not 1.
- **Adding the two counts.** Each left value goes with each right value, so they multiply. Let them run `min-size-identity`: adding gives 6, not 1.
- **Marking block p and not block p + 1.** At place 0 the step size is 0, so the loop never ends. Any test shows it, `example-1` too.
- **A 32-bit total.** `large-identical` has 166,661,666,700,000 triplets. In C++ and Java, the product of two counts can overflow too.

## Prerequisites

- An array of positions: where each value sits.
- Running counts, and why adding up a long range every time is slow.
- Powers of two. Seeing a Fenwick tree before helps, but the lesson builds one.

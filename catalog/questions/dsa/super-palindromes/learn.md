## Pattern

Build the candidates instead of searching for them. When only numbers of one shape can count, list those and test each one.

## Key insight

The root of a special number must itself be a palindrome, and has at most 9 digits. Only about 110,000 palindromes are that short. The first half of a palindrome decides the rest, so all of them can be built directly.

## Questions that lead there

1. Show `question`. Which columns have a yes in both rows? What goes wrong for 676?
2. The range can end near 10^18. What could you walk over that is much smaller than the range?
3. Show `every-root`, then step through it. Which of the two numbers fails at root 4, and which at root 10?
4. How many roots is that when the right end has 18 digits?
5. Show `worth-trying`. Before squaring anything, which of these roots can you cross out? Step on to check.
6. Root 26 has a square that is a palindrome. Why is it safe to cross it out?
7. Choose the first three digits of a palindrome with five digits. How many of the others can you still choose?
8. Show `build` and step to the odd length. Why is the middle digit not copied?
9. How long must a half be to reach a root with 9 digits? Step on to the lengths.
10. Which palindromes do halves 1 and 2 give? Are they in order? What must we do before the walk?
11. Show `walk`, then step through it. Why does the walk go on after a square that is too small, but stop at one that is too large?

## Traps

- **Checking only the square.** Ask: "Is 264 a palindrome?" Let them run `palindrome-square-of-non-palindrome`.
- **Leaving out the left end.** Ask: "Does the range include its ends?" Let them run `both-ends-are-special`.
- **Stopping at a square that is too small.** Ask: "Is the next square larger or smaller?" Let them run `example-2`.
- **Building only odd lengths.** Ask: "Which half gives 11?" Let them run `example-2`.
- **Copying the middle digit in both cases.** Ask: "Which half gives the root 1?" Let them run `single-one`.
- **Walking the list unsorted.** Ask: "What is the first number your list holds?" Let them run `example-1`.
- **Halves that are too short.** Ask: "Which half gives a root with 9 digits?" Let them run `large-full-span`.
- **Squaring in 32 bits.** Ask: "How large is the square of 100001?" Let them run `big-root-square`.

## Prerequisites

- Turning a number into text and reversing it.
- Sorting a list, and stopping a loop early when the values only grow.

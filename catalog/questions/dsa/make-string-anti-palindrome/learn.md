## Pattern

Greedy placement: fix the positions that are read first, then give each later position the smallest letter it may hold.

## Key insight

Cut the alphabetical list of letters in the middle. At most one letter is in both halves, so only that letter can clash. Its copies in the back wait for pairs that have a different letter in front.

## Questions that lead there

1. Show `question`. Which two positions does the first box form a pair with, and what may they not do?
2. What is the smallest arrangement if you ignore the pairs?
3. Show `arrangements`. At the first step, where does that arrangement break, and why there?
4. Step through the rest. Which row never changes?
5. How many pairs can one letter be in? When does that make the task impossible?
6. So what can go in the front straight away?
7. Which box of the back is read first? Show `fill-back` and ask which box to fill first.
8. Step once. Why not take the smallest letter left? Which one do you take?
9. Step to where the front letter changes. Can anything left still clash?
10. Could the letters run out before every box is filled? Count the larger letters.

## Traps

- **Returning the letters in alphabetical order.** Ask which two letters meet in the middle. Let them run `sorted-fails-trap`.
- **Filling the back from the end of the string inward.** The small letters land in the positions that matter least. Let them run `mixed-ten`.
- **Swapping a clashing letter with the last one.** It removes the clash, but it moves a large letter forward. Let them run `four-letters-three`.
- **Forgetting the count check.** Ask how many pairs three copies of a letter need. Let them run `example-2`.

## Prerequisites

- Counting letters, and sorting a string.
- Comparing two strings in alphabetical order.
- Saying why a greedy choice is safe, at least informally.

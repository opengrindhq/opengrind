## Pattern

Greedy with a max-heap: take the largest number each move, then put its smaller version back so it can compete again.

## Key insight

Each starting number offers a row of scores that never rises. So the largest number on offer now is the largest one left anywhere, and taking it each time collects the k largest of all. A max-heap hands over that number without reading the rest.

## Questions that lead there

1. Show `question`. Which number would you take first? What goes back in its place?
2. After a number has been taken, can it still be the best choice later?
3. How would you do it with no cleverness at all? Show `scan`, then step through it. Stop at move 5: where did that 10 come from?
4. Could taking the largest now ever cost you later? Show `all-scores` up to the rows. What does one row say, and can a row ever rise?
5. Six moves score six numbers of that grid. What is the most they can add up to? Show the six largest.
6. Can six moves really collect those six? What order do they come in?
7. With 100,000 numbers and 100,000 moves, how many reads does the scan make? How many numbers did the last move change?
8. What would you want to hold the numbers in, if you only ever ask for the largest? Show `heap-moves`, then step through it.
9. How large can the score get, and does it fit in 32 bits?

## Traps

- **Taking the largest starting numbers once.** Ask: "Is a number you have taken ever worth taking again?" Let them run `reuse-wins`.
- **Rounding down.** Ask what a third of 4 becomes under the rule. Let them run `single-twice`.
- **Using a min-heap.** Python's plain heap functions and Java's default hand over the smallest number. Let them run `example-1`.
- **Keeping the score in 32 bits.** Ask for the score when every number is a billion. Let them run `large-all-max`.

## Prerequisites

- Arrays and a single pass over them.
- What a heap promises: the largest (or smallest) item in front, with quick adding and removing.

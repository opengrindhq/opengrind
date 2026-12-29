## Pattern

Sort, then make a greedy choice around the middle: move only the values that sit on the wrong side of the target, and only as far as the target.

## Key insight

For k to sit in the middle place, every place up to the middle must hold k or less, and every place after it k or more. Only one of those two sides can be wrong, and each wrong value pays its distance to k.

## Questions that lead there

1. Show `question`. What is the median of this array? Which of the two middle values counts?
2. Which place does the median have once the array is sorted? Try an odd length and an even one.
3. Show `middle-alone`, only the first row. The middle is 8 and we want 4. What is the first thing you would try?
4. Show the second row. What is wrong with this row now?
5. Show the last row. Why is the median not 4?
6. How many values must be 4 or less before a 4 can sit at place 3?
7. Which values are the cheapest ones to bring down to 4 or less?
8. Show `come-down`, only its start. Which stacks will you check, and which can you leave alone? Now step through it.
9. Why did the stack at place 0 cost nothing? Would lowering it help anyone?
10. What changes when the middle is below k? Show `go-up`, then step through it.
11. What does the loop add up to when the median is already k?

## Traps

- **Moving only the median.** Ask: "Sort again after your change. What is in the middle now?" Let them run `trap-median-only`.
- **Taking the smaller middle value for an even length.** Ask: "Four values, places 0 to 3. Which place holds the larger middle one?" Let them run `even-length-upper-middle`.
- **Paying for every value above k.** Ask: "The median is coming down. Does a value to the right of it have to move?" Let them run `example-1`.
- **Bringing every value on the side exactly to k.** Ask: "This value is already below k. What do you gain by raising it?" Let them run `example-4`.
- **Reading the middle before sorting.** Ask: "Is the middle of the input the middle of the sorted order?" Let them run `decreasing-run`.
- **Keeping the total in 32 bits.** Ask: "Three values each move by almost a billion. How large is the sum?" Let them run `value-limits-down`.

## Prerequisites

- Sorting a list, and what a place in sorted order says about the values around it.
- What a median is.
- Saying why a greedy choice is safe, at least informally.

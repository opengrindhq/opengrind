## Pattern

Interval dynamic programming: solve each window of the string once, from the smaller windows a pick leaves.

## Key insight

Only the largest letter of a window can come first. The rest is the larger of what its two sides build, and each side is a smaller window with the same question.

## Questions that lead there

1. Show `question`. You take a letter and keep one side. What are the two choices in every move?
2. Two strings start with different letters. Which one is larger? So which letter of the window should come first?
3. This string has two of its largest letter. Does it matter which one you take?
4. After a pick, two sides are left. How would you find out which one to keep?
5. Show `both-sides`, then step through it. What does `bcac` build from its first `c`, and what from its last?
6. Look at the orange pieces at the end. What was wasted? What happens when all 100 letters are equal?
7. What do you need to know about a window to work out its answer? Does it matter how you got there?
8. How many windows can a string of `n` letters have?
9. Show `boxes`, then step through it. At the window `bca`, what work is left to do?
10. What does an empty side build?

## Traps

- **Keeping the longer side.** Ask what each side can build, not how long it is. Let them run `side-choice-trap`.
- **Taking only the first copy of the largest letter.** Ask what each copy leaves behind. Let them run `example-4`.
- **Solving the same window again and again.** The answers are right, but `full-row` has 100 equal letters and never finishes. Ask where a solved window's string could be kept.

## Prerequisites

- Recursion on a part of a string, with a rule for the empty part.
- Dictionary order: how two strings compare.
- Saving the answers of a recursive function.

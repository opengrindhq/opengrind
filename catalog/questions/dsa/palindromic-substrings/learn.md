## Pattern

Grow outward from each middle. Every palindrome has one middle, a letter or the gap between two letters. Start there and add a matching pair at a time, instead of checking each piece from scratch.

## Key insight

A piece of three letters or more is a palindrome exactly when its two end letters match and the piece inside them is a palindrome. So the palindromes round one middle nest inside each other. Each matching pair out is one more, for one comparison. The first pair that differs ends that middle for good.

## Questions that lead there

1. Show `question`. Which pieces of `abaab` read the same both ways? Does a single letter count? Do two equal pieces at different places count once or twice?
2. How many pieces does a string of n letters have, and how would you check one?
3. Show `every-piece` and step through it. Each cell is one piece, its row the start and its column the end. How many comparisons can one piece take, and what does that make the total?
4. At the piece from 0 to 3, the walk compares `b` and `a` at 1 and 2. Which other cell is walked again for the same pair? What does that say about the waste?
5. If you know a piece is a palindrome and the letters on both sides of it match, what do you know about the bigger piece?
6. Where is the middle of `aba`? Where is the middle of `aa`? How many middles does a string of n letters have?
7. Show `middles` and step through it. Before each step, ask which cells of the grid this middle can reach, and where it will stop. Why is `abaab` crossed out without a check?
8. Why is every piece settled by exactly one middle? Point at the slanting line each middle walks.
9. Each middle costs one comparison per palindrome it finds, plus one. What does that make the total, and which string is the worst case?

## Traps

- **Even lengths.** Ask where the middle of a palindrome with an even number of letters sits. Let them run `double-letter-pair`.
- **Repeats.** Ask whether the same palindrome at two places is one piece or two. Let them run `same-letters`.
- **Running off the ends.** Ask what stops the growing besides a pair that differs, and what `s[-1]` reads in Python. Let them run `two-same`.

## Prerequisites

- Comparing characters by index, and walking two indices in opposite or outward directions.
- Counting over nested loops, and the cost of each.

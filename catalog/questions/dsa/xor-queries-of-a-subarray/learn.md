## Pattern

Prefix XOR: store the XOR of everything before each position once, then answer any range by combining two stored entries.

## Key insight

The entry up to the right end covers the range, plus everything before its left end. That extra part has a stored entry too. XOR it in, and every extra value is there twice. A value XORed in twice cancels, so only the range is left.

## Questions that lead there

1. Show `question`. Which values does the last query cover, and are both ends counted?
2. What is the plainest way to answer one query? Show `every-range`, then step through it. Which values were read more than once?
3. How many steps could that take for 30,000 values and 30,000 queries?
4. The list never changes. What could you work out once, before any query?
5. How would you fill in the XOR of everything before each position? Show `build`, then step through it. What does each new entry reuse?
6. The entry past the right end covers the range. What else does it cover?
7. Take a number, XOR in 9, then XOR in 9 again. What do you have? Show `flip-back`, then step through it.
8. So how can you remove the values before the left end? Which entry holds exactly those?
9. Show `cancel`, then step through it. Which values are crossed out, and why is that allowed?
10. When a range starts at position 0, what is XORed in? What would be missing without that first entry?
11. What do the filling and one query cost now?

## Traps

- **Carrying over sums.** Storing running sums and subtracting gives the sum of a range. Ask what 1 plus 3 is, and what 1 XOR 3 is. Let them run `sum-trap`.
- **Subtracting two stored XORs.** Subtraction undoes addition, not XOR. Ask which operation undoes XOR. Let them run `offset-range`.
- **Leaving the front in.** Ask whether the answer still includes values before the left end. Let them run `offset-range`.
- **Missing the last value.** The entry at the right position stops just before that value. Ask which entry includes it. Let them run `endpoint-trap`.

## Prerequisites

- What XOR does to two numbers, digit by digit in binary.
- Positions in a list, starting at 0.
- One pass over a list to build a second list.

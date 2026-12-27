## Pattern

A calculator that reads an expression with one function for each level of precedence, where every part returns a table of terms instead of one number.

## Key insight

Two terms can be added exactly when they hold the same names. So keep one coefficient for each sorted list of names, and let every part of the expression give back such a table.

## Questions that lead there

1. Show `question`. Which variables have a value, and which stay in the answer?
2. A plain calculator keeps one number as it reads. Why is that not enough here?
3. In `x * 2 + y * x - 4` with `y` equal to 3, which parts can be added together? How can you tell?
4. What would you store so that the second part finds the first? Show `like-terms`, then step through it.
5. What does the table for a plain number look like? And for a known variable?
6. How do you multiply `( a + 1 )` by `( a + 1 )` on paper? Show `pairs`, then step through it.
7. What happens to `b * a + a * b` if you join the names and don't sort them? Show `unsorted`.
8. How do you make sure `*` is done before `+`, and a bracket before both? Show `parts`, then step through it.
9. When is it safe to throw away a row whose coefficient is 0?
10. In what order do the rows go into the answer?

## Traps

- **Names left in the order they were read.** Ask whether b times a and a times b land in the same row. Let them run `order-trap`.
- **Rows with coefficient 0 left in.** Ask what x minus x should return. Let them run `cancel-to-nothing`.
- **Ties not ordered by name.** Ask which of two terms with two names each comes first. Let them run `ties-by-name`.
- **The coefficient 1 or -1 left out.** The answer still writes it. Let them run `square-difference`.
- **A known value never put in.** Ask what a listed variable should be read as. Let them run `known-substitution`.

## Prerequisites

- Hash maps with a list or a joined string as the key.
- Recursion, enough to follow a function that calls itself for a bracket.
- Multiplying out two brackets by hand.

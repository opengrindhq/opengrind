## Pattern

Prefix sums: work out the total up to every place once, then answer any range with one subtraction.

## Key insight

The total up to the right end holds the range we want, plus everything before its left end. That extra part is a stored total too, so subtracting it leaves exactly the range. The total before the first number is 0, and it is stored like the rest.

## Questions that lead there

1. Show `question`. Which numbers does the first call add, and are both ends counted?
2. What is the plainest way to answer a call? Show `every-range`, then step through it. Which numbers were added more than once?
3. What does that cost for 10,000 queries over 10,000 numbers?
4. The list never changes. What could you work out once, when the object is made?
5. Suppose you know the sum of the first 4 numbers and the sum of the first 1. What is the sum from index 1 to index 3?
6. How would you fill in those totals in one pass? Show `build`, then step through it. What does each new entry reuse?
7. Why does `totals` start with a 0, and what does the last entry hold?
8. For `sum_range(1, 3)`, which entry holds everything up to and including index 3, and which holds everything before index 1? Show `subtract`, then step through it.
9. Which numbers are in both totals, and what happens to them?
10. At `sum_range(0, 5)`, what is taken away? What would go wrong without that entry? Show `no-zero`, then step through it.
11. What do building and one query cost now?

## Traps

- **No total before index 0.** Ask: "The range starts at the front. What do you take away, and where is it stored?" Let them run `from-the-start-trap`.
- **Leaving out the right end.** The total at the right index stops just before that number. Ask: "Which total includes the number at the right end?" Let them run `one-large-negative`.

## Prerequisites

- Lists and their indices, starting at 0.
- One pass over a list to build a second list.
- Writing a class whose methods share a field.

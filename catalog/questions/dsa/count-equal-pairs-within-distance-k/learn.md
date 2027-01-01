## Pattern

A sliding window of the last `k` positions, kept as a hash map from each number to how many times it appears there.

## Key insight

A position's partners are the equal numbers among the `k` positions before it. Only how many there are matters, so one look at a running count finds them all. Moving on adds one number to the counts and takes away at most one.

## Questions that lead there

1. Show `question`. Do positions 0 and 3 make a pair? Do positions 0 and 5?
2. How would you count the pairs with no cleverness at all? Show `one-by-one`, then step through it.
3. With 100,000 numbers and a `k` just as large, about how many comparisons is that?
4. Stand at position 3 and look back. Which earlier positions could pair with it?
5. To add to the answer, do you need to know where the equal numbers are, or only how many there are?
6. What could you keep that gives that number in one look? Show `last-k`, and step to position 3.
7. Now move to position 4. Which number is too far back, and which one is new?
8. Step to the end. Position 5 has three earlier 5s. Why does it find only one partner?
9. Why does a position's own number go into the map after the look?

## Traps

- **Removing a position one step too early.** Position `j - k` is exactly `k` back and still counts. Ask: "How far back is the oldest position you still keep?" Let them run `gap-exactly-k`.
- **Adding the number before the look.** Each position then counts itself. Let them run `single-value`, which has no pair at all.
- **Never removing anything.** Equal numbers too far apart get counted. Let them run `far-apart`.
- **Keeping only the last position of each number.** A position can have several partners. Let them run `all-equal-small`.
- **A 32-bit count.** In C++ or Java, let them run `all-equal-max`, where the answer is almost 5 billion.

## Prerequisites

- Arrays and a single pass over them.
- A hash map: adding to a count and reading it back.

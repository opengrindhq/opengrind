## Pattern

Compare two values directly, with no cases for their signs.

## Key insight

Greater means further right on the number line, on both sides of zero. One comparison answers that, so the signs never need cases of their own.

## Questions that lead there

1. Show `question`. Which number is greater, and how do you know?
2. Now take -4 and -9. Which one is greater? Is it the one that looks bigger?
3. How would you turn that into rules, one for each pair of signs? Show `sign-cases`, then step through it.
4. Why does the rule turn around when both numbers are below zero?
5. On the number line, where is the greater number, whatever the signs are?
6. So how many questions do we need to ask? Show `compare-once`, then step through it.
7. Which numbers are greater than `a`? What happens when `b` is one of them? Show `compare-other`, then step through it.
8. What does the code return when the two numbers are equal? Is that allowed?
9. What goes wrong if we only ask which number is farther from zero? Show `farther-from-zero`, then step through it.

## Traps

- **Comparing distances from zero.** Ask which of -7 and 3 is further right. Let them run `abs-trap`.
- **Using the farther-from-zero rule when both numbers are negative.** Ask which of -2 and -1 is greater. Let them run `both-negative`.
- **Starting a "greatest so far" at 0.** Ask what comes back when both numbers are below zero. Let them run `both-negative`.
- **Forgetting the tie.** Code that returns only when `a > b` or when `b > a` returns nothing for equal numbers. Let them run `example-3`.

## Prerequisites

- Negative numbers, and where they sit on a number line.
- An `if` statement and a comparison with `>`.

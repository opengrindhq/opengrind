## Pattern

Counting what fails: when "at least" is hard to count, count the strings that have too few, and correct for the overlaps.

## Key insight

A string fails when it has no l, no t, or fewer than two e's. Each of those counts is one or two powers. Add the single counts, subtract the pairs and add the triple, and every failing string is counted exactly once.

## Questions that lead there

1. Show `question`. Does the order of the letters matter? So what must a string hold?
2. You read a string one letter at a time. What do you need to remember about it? Does a third e matter?
3. How many different groups of strings is that? Show `twelve-counts`, then step through it.
4. In the last step, which three boxes fill the last box, and why those?
5. Now forget the loop. How many strings have no l at all?
6. Which three rules can a failing string break?
7. How many strings have fewer than two e's? What are the two cases? Show `few-e`, then step through it.
8. You take away the strings for each broken rule. How many times does "team" go? And "moon"?
9. How do you put that right? Show `once-each`, then step through it.
10. At the end, why has every failing string gone exactly once?

## Traps

- **Asking for only one e.** Ask: "Can you make leet from l, e and t?" Let them run `three-letters-trap`.
- **Dropping strings with three e's.** In the twelve counts, a third e must stay in the last line. Let them run `five-letters-trap`.
- **Leaving out the triple.** Ask how often "moon" has been counted after the pairs. Let them run `two-letters`.
- **A negative remainder.** In C++, Java and JavaScript, subtracting reduced values can go below zero. Let them run `nine-letters`.

## Prerequisites

- Powers as counts: 25 choices in each of n places make 25^n strings.
- Taking sums, products and differences modulo a number.
- Fast powers by repeated squaring.

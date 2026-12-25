## Pattern

Count each bit's contribution. To add up many XOR totals, count how many of them have a 1 in each binary place, without building any.

## Key insight

Pick a number that has a 1 in some place. Adding it to a subset flips that place in the XOR total. So the subsets pair up, one with a 1 there and one without, and exactly half of all the subsets have it. A place that no number has adds nothing. The OR of the list holds exactly the places that count.

## Questions that lead there

1. Show `question`. How many subsets are there, and what is the XOR total of each?
2. How would you go through every subset in code? Show `every-subset`, then step through it.
3. What does one more number do to the number of rows?
4. We added the table row by row. What would you need to know to add it column by column?
5. Look at the fours place. Which numbers have a 1 there? What happens to that digit when 5 joins a subset?
6. Show `pair-up`, first the pairs, then the orange ones. How many 1s does each pair have? So how many does the column have?
7. Did that count depend on the other numbers?
8. What about a place that no number has?
9. How do you collect every place that appears, in one pass? Show `columns`, then step through it.
10. How do you get the answer from the last value of combined?

## Traps

- **Only the full list.** Ask how many subsets there are, and whether the full list is the only one counted. Let them run `whole-set-trap`.
- **OR inside a subset.** Ask what 3 XOR 1 is, and whether OR gives the same. Let them run `or-not-xor-trap`.
- **Adding the numbers instead of using OR.** Two numbers that share a place still give one column. Let them run `two-equal`.
- **Counting every subset instead of half.** Ask how many of the two subsets of a one-number list have a 1 in a given place. Let them run `single-thirteen`.

## Prerequisites

- Binary digits, XOR and OR.
- Going through every subset with a bit mask.

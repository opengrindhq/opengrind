## Pattern

Counting matching pairs in one pass, with a table of how many copies of each value came earlier.

## Key insight

Each value has exactly one partner: the target minus the value. Every earlier copy of that partner makes one pair with the current position, so one look in the table counts them all. Each pair is counted once, at its later position.

## Questions that lead there

1. Show `question`. Which pairs of positions add up to 6?
2. Show `every-pair`, then step through it. How many cells does one sum settle?
3. How many pairs are there in an array of 100,000 values?
4. Take the 7, with target 6. Which value could finish its pair? Could any other?
5. When you reach a value, what do you need to know about the values before it?
6. The 1 came by once. If it had come by three times, how many pairs would a 5 make?
7. Show `partners`, then step through it. How many cells does one look settle?
8. Position 0 finds nothing. Why is none of its pairs lost?
9. Four 2s and a target of 4: what is the partner of a 2? Show `own-partner`, then step through it.
10. What would the first 2 find if it joined the table before looking?
11. How large can the answer get? Which integer size holds it?

## Traps

- **Remembering only which values came by.** Ask: "The array holds two 1s and one 2, and the target is 3. How many pairs does the 2 make?" Show the picture "A set forgets the copies", then let them run `repeats-count`.
- **Adding the value to the table before looking up its partner.** Ask: "One 5 and a target of 10: how many pairs?" Let them run `single-element`.
- **Halving a total to undo double counting.** Ask: "Three 2s with a target of 4: how many pairs are there, and what does your total give before and after halving?" Let them run `same-value-half`.
- **Keeping the answer in 32 bits.** Ask: "What if all 100,000 values are 0 and the target is 0?" Let them run `all-zero-large`.

## Prerequisites

- Arrays and a single pass over them.
- Reading a table (a hash map) by key, and what one look costs.
- Pairs of positions, and counting each pair once.

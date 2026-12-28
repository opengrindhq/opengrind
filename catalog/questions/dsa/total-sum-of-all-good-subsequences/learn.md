## Pattern

Dynamic programming over an array, with a count and a total for each possible last value.

## Key insight

Only the last number decides what can follow a subsequence. So keep how many end in each value and their total. A new number x joins everything that ends in x - 1 or x + 1, and each one it joins gains an x.

## Questions that lead there

1. Show `question`. Why is 4 then 3 then 4 good, and 3 then 5 not?
2. The array has two 4s. Is each one by itself a different subsequence?
3. How would you list every good subsequence, one number at a time? Show `list-all`, then step through it.
4. Why do the old ones stay in the list after a number follows them?
5. How long can that list get when the numbers take turns between 4 and 5?
6. What did you look at to decide whether x could follow a subsequence?
7. Show `whole-rows`, then step through it. Can x ever join only part of a row?
8. Two subsequences total 10, and each gains a 4. What do they total now? What did you need to know about them?
9. Two rows end in 4. Can a later number join one and not the other? So how many pairs do you keep?
10. Show `value-totals`, then step through it. Which columns does x read, and which one does it change?
11. What goes wrong if x is added only once to each side's total? Show `added-once`, then step through it.
12. Why are the new count and total added to the old ones, not written over them?

## Traps

- **Joining only the value below.** Ask whether a step down by one is allowed. Let them run `descending-pair`.
- **Adding x once a side.** Ask: "How many subsequences are in that total, and how many of them gain x?" Let them run `example-1`.
- **Forgetting x alone.** Every number is a good subsequence by itself. Let them run `single-value`.
- **Writing over the old count and total.** The earlier subsequences that end in x can still be joined. Let them run `mirror-ladder`.
- **Dropping equal picks.** Equal values at different positions count apart. Let them run `three-sevens`.
- **No cell below 0.** Ask what a new number 0 reads one below itself. In C++, Java and JavaScript that is outside the array. Let them run `zero-and-one`.
- **No modulus on the count.** Ask how big the counts get when four values repeat for 100,000 numbers. A 64-bit integer overflows. Let them run `max-size-small-values`.

## Prerequisites

- Subsequences: leaving out elements and keeping the order.
- Arrays used as a lookup by value.
- Working modulo a number while adding and multiplying.

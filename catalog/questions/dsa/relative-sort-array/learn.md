## Pattern

Counting sort: count each value, then write the values out in the order the task asks for.

## Key insight

The order is already known: arr2 first, then the values going up. Only the number of copies is missing. Values never go past 1000, so one counter for each value holds that. A walk along arr2 and a walk up the values then write the answer, with no sort.

## Questions that lead there

1. Show `question`. Where do the coloured numbers go, and where do the plain ones go?
2. How could an ordinary sort follow arr2? What would you give it to compare?
3. What rank should a number get when arr2 doesn't have it? Show `rank`, then step through it.
4. The plain numbers all share one rank. What decides their order?
5. Look at the answer again. Before reading arr1, what do you already know about its order? What is still missing?
6. How many different values can there be? Could you keep one counter for each? Show `tally`, then step through it.
7. With the counters full, what does arr2 tell you to write first, and how many copies? Show `write-order`, then step through it.
8. Why set a counter back to 0 after writing its copies?
9. Which counters still hold something, and in what order do they stand? Show `write-rest`, then step through it.
10. How far must that last walk go?

## Traps

- **Leftover values in input order.** Ask what order the task wants for values that are not in arr2. Let them run `leftover-unsorted`.
- **Writing a matched value once.** Ask how many copies of each value the answer should have. Let them run `repeated-matches`.
- **Not clearing a counter.** Ask what the last walk does when it reaches a number of arr2. Let them run `single-value`.
- **Missing the largest value.** Ask which value the last walk ends on, and how many counters the values 0 to 1000 need. Let them run `leftover-at-top`.

## Prerequisites

- Sorting a list with a custom key.
- Counting occurrences with a list indexed by value.

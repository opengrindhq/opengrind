## Try every number at every step

Treat each value from 0 to 99999 as a point. From a value, one step leads to up to `n` other values, one for each number in `arr`. Find the fewest steps from `start` to `end` with a breadth-first search. The search visits values in rounds: everything reached in one step, then in two, and so on. The first round that contains `end` gives the answer.

Taking every entry of `arr` at every value is correct, but `arr` may repeat numbers. Each repeat does the same work again. With `n` up to 10^4 and 100000 values, that is too much work in the worst case.

## Drop repeats, then search

Build the set of distinct numbers in `arr`. Use only those in the search. The rest of the search is the same as before: a distance array over the values, a queue, and a stop as soon as `end` is reached. Every value is expanded at most once, since its distance is fixed the first time it is reached.

Walk through example 1, `arr = [2, 5]`, `start = 3`, `end = 30`:

- Start at 3, distance 0.
- One step: 3 times 2 is 6, and 3 times 5 is 15. Both get distance 1.
- Two steps: 6 times 5 is 30, which is `end`. Its distance is 2, so the answer is 2.

Time is O(100000 times d), where d is the number of distinct numbers, at most 10^4. Space is O(100000) for the distances. If `start` equals `end`, the answer is 0 before any search.

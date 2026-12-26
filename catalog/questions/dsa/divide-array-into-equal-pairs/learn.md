## Pattern

Read the values once: keep a set of those still waiting for a partner, and let each new pair take one out.

## Key insight

A value can pair only with another copy of itself, and it doesn't matter which copy. So a copy either finds an earlier one waiting, or waits itself. The split exists when nothing is waiting at the end.

## Questions that lead there

1. Show `question`. What can a 7 be paired with? Does it matter where that partner sits?
2. How would you find each partner directly? How many comparisons could that take for 1,000 elements?
3. How could you bring equal values together, so that you never have to search?
4. Show `sorted-pairs`, then step through it. Why does the bracket move on by two boxes, not one?
5. Show `no-partner-left`. Before the last step, ask what happens to the third 8. Why can the check stop there?
6. Did we need the values in order, or only to know whether each copy finds a partner?
7. Read `[5, 6, 5, 6]` once, left to right. What must you remember when you reach the second 5?
8. Show `waiting-set`, then step through it. Before each step, ask whether the value joins the set or leaves it.
9. Show `left-waiting`, then step through it. What is in the set at the end, and what does that say about those values?

## Traps

- **Pairing the list as it stands.** Ask whether partners must sit next to each other. Let them run `unsorted-pairs-trap`.
- **Asking only for two copies of each value.** Ask what happens to a third copy. Let them run `odd-counts-trap`.
- **Checking that the set's size is even.** Ask how many values are left in the set, and whether they can pair with each other. Let them run `example-2`.

## Prerequisites

- Adding to a set, removing from it, and asking whether a value is in it.
- Sorting a list.

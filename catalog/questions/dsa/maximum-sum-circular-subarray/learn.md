## Pattern

Kadane's algorithm run for the largest and the smallest total in one pass, and one fact about a ring: a run that wraps is the ring minus a straight run.

## Key insight

A run that wraps leaves out one straight run in the middle. The ring's total never changes, so the best run that wraps is what remains after cutting out the smallest straight run.

## Questions that lead there

1. Show `question`. What can a run do here that it can't do in a plain list?
2. How would you find the best run with no cleverness at all? Show `every-run`, then step through it. Which runs are the orange cells?
3. How many sums is that for 30,000 numbers?
4. Forget the wrap for a moment. At each number, what are the two choices for a run that ends there? Show `largest`, then step through it.
5. When is the run before worth joining, and when should you drop it?
6. Which runs did that pass never look at?
7. Show `rest-of-ring` one stage at a time. What do you notice about the numbers a wrapping run leaves out?
8. The ring's total is fixed. So which run in the middle should you cut out?
9. How would you find that run in the same pass? Show `smallest`, then step through it. How do you get the answer at the last step?
10. What if every number is negative? Show `nothing-left`, then step through it. What does the 0 stand for?

## Traps

- **Ignoring the wrap.** Ask: "Can a run start near the end and carry on at the start?" Let them run `wrap-wins`.
- **Forgetting the all-negative case.** Ask what is left when the run cut out is the whole ring. Let them run `all-negative-mixed`.
- **Resetting the running totals to zero.** Zero is the total of no numbers, and a run needs at least one. Let them run `lone-negative`.
- **Scanning the list written twice.** That finds runs that wrap, but it can count a number twice. Ask how long a run may get. Let them run `rising-positive`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a running total and the best value so far. Maximum Subarray is good practice first.

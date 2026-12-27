## Pattern

Exponential search: double the index until you have gone far enough, then binary search the last gap. It fits any sorted data whose end you don't know, or whose answer is likely near the front.

## Key insight

A read past the end tells you the same thing as a value that is too big: look further left. So you never need the length. You need one index that is too small and one that is not, and doubling finds both quickly.

## Questions that lead there

1. Show `question`. What can your code learn from one read? How would it ever notice the end?
2. What would you do with no cleverness at all? Show `in-order`, then step through it. How many indexes does one read rule out?
3. Why can't you just start in the middle?
4. Show `one-read` up to the small value. We read one index. What do you now know about the ones before it?
5. Show the failed read, then the big value. Do these two tell you different things, or the same thing?
6. Show the first blue. If `k` is in the list, where must it be?
7. To halve, you need one orange index and one blue one. Index 0 is orange. How would you find a blue one without reading everything? What if you step by 100 each time?
8. Show `double`, then step through it. Which index was crossed out without a read? Why is that safe?
9. Where can the first blue be now? Show `halve`, then step through it. When the middle is blue, why does `hi` stay on it?
10. The loop is done. What is left to check? Show `not-there`, then step through it.
11. What should the doubling do when it lands exactly on `k`? Show `jumps-past`, then step through it.

## Traps

- **Doubling past a match.** Ask: "The probe holds the very number you want. Does your loop stop?" Let them run `probe-hits-k`.
- **Treating a failed read as a small value.** Ask: "The middle is past the end. Which way should you go?" If it moves the low end up, the search walks off the list. Let them run `large-last`.
- **Forgetting index 0.** The doubling starts at 1, so nothing else reads the first value. Let them run `single-hit`.
- **Skipping the last check.** The search always ends on some index, even when the number is missing. Let them run `example-2`.

## Prerequisites

- Sorted lists, and what the order promises.
- Binary search on a range with two known ends.
- Catching a failed read in your language.

## Pattern

A hash set of the names in use, and a hash map that remembers where each name's search stopped.

## Key insight

A name in use is never given back. So a number that was taken for `doc` once is taken for every later `doc`, and the next search can start after it.

## Questions that lead there

1. Show `question`. Which folders keep the name they ask for, and which don't?
2. How can you tell quickly whether a name is in use?
3. The name is taken. How would you find the smallest number with no cleverness at all?
4. Show `from-one`, then step through it. Compare the last two `doc` rows. Which checks happen twice?
5. How many checks is that if 50,000 requests all ask for the same name?
6. Can a number that was taken for `doc` ever become free again? So where could the next `doc` search start?
7. Show `resume`, then step through it. What do the orange cells stand for, and why are they safe to skip?
8. Why does `doc(2)` need a number of its own, apart from the one for `doc`?
9. At the fourth request the search started at 2 and still had to move on. Who took `doc(2)`?
10. What goes wrong if you trust the remembered number? Show `no-check`, then step through it.

## Traps

- **Handing out the number without checking.** Ask: "Could someone have asked for that exact name already?" Let them run `typed-suffix-first`.
- **Forgetting that the new name is now in use.** Ask: "You gave out x(1). What if the next request asks for x(1)?" Let them run `mixed-repeats`.
- **One number shared by every name.** Ask: "Has this name been searched before, or was it another one?" Let them run `mixed-repeats`.
- **Taking the brackets apart.** Ask: "Is the 9 in file(9) a number to raise, or part of the name?" Let them run `bracket-number-name`.
- **Counting later names as taken.** Ask: "Has that folder been created yet?" Let them run `example-1`.
- **Starting from one on every repeat.** The answers are right, but it is too slow. Let them run `long-run-same`.

## Prerequisites

- Hash sets and hash maps, and what a lookup costs.
- Building a text from a name and a number.

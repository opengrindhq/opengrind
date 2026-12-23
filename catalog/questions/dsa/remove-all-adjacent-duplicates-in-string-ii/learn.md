## Pattern

A stack of runs: each entry is a letter and how many of it stand in a row, and a run leaves when its count reaches k.

## Key insight

Deleting a run only joins the last letter kept with the next letter read. So the run on top of the stack is the only one that can grow, and every run needs to remember its own count.

## Questions that lead there

1. Show `question`. Which letters can go here, and what stands side by side afterwards?
2. What if you just do what the question says, one removal at a time? Show `delete-and-search`, then step through it.
3. No three `a`'s touched at first. What made them neighbours?
4. How much of the string does each pass read again? How many passes could 100,000 letters need when k is 2?
5. Now read only once. A run has just been deleted: which two letters meet?
6. So which part of what you kept can the next letter join?
7. What must you remember about that part to know when it is full? Show `runs-on-stack`, then step through it.
8. After the `b`'s go, how does the stack know that two `a`'s are waiting?
9. What if the same letter waits lower down, with another run on top? Show `same-letter-below`, then step through it.
10. Would one count for the whole string do? Show `count-forgotten`, then step through it.
11. The string is over. How do you turn the stack into the answer?

## Traps

- **Handling each run of the original string once.** Ask: "After the b's go, what stands beside the first two a's?" Let them run `merge-after-removal`.
- **Setting the count to zero after a removal.** Ask: "How many equal letters stand at the end now?" Let them run `nested-pair`.
- **Deleting a whole long run.** Ask: "If seven equal letters stand in a row and k is 3, how many stay?" Let them run `one-long-run`.
- **Writing each letter once at the end.** Ask what the count of a run that stays is for. Let them run `runs-too-short`.

## Prerequisites

- Strings and one pass over their letters.
- A list you can add to and take from at one end.

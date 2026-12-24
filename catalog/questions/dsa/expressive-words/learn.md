## Pattern

Two pointers, one in each string, moving forward one run at a time. The two runs are measured and compared under a rule about their sizes.

## Key insight

Growing never adds, removes or reorders runs. So the first run of the word can only become the first run of s, the second only the second, and so on. Each pair is checked on its own: same letter, and sizes that are equal, or a shorter run in the word where s has three or more.

## Questions that lead there

1. Show `question`. What are the runs of s? What are the runs of the first word?
2. How would you find out with no cleverness at all whether one word can become s? Show `every-stretch`, then step through it.
3. In that tree, which boxes were hopeless before the second run was even picked? Why?
4. Can growing add a new run, or swap two runs? So which run of s can the word's first run become?
5. Take one pair of runs with the same letter. When do their sizes match? Let them fill in the cases, then show `size-rule` one group at a time.
6. Now check a whole word without building anything. What do you measure, and where do you move next? Show `walk`, then step through it. Before each step, ask whether the pair matches.
7. One string is used up. Is the word stretchy? Show `both-end`, then step through it.
8. How many times is each letter read?

## Traps

- **Growing to two.** Ask: "What size does the run have after you add to it? Is that allowed?" Let them run `short-stretch-trap`.
- **Asking for equal sizes only.** Ask: "The word has two and s has four. Is that a failure?" Let them run `stretch-needed-trap`.
- **Shrinking a run.** Ask: "The word has four and s has three. Which step gets you there?" Let them run `too-long-run`.
- **Stopping when one string ends.** Ask: "What about the letters left in the other one?" Let them run `left-over-trap`.

## Prerequisites

- Walking two strings with a position in each.
- Measuring a run of equal letters with an inner loop.

## Pattern

A running maximum: one walk that moves the cut only when a value forces it.

## Key insight

A value smaller than the left part's largest can't stay on the right, so every cut before it fails. The cut moves to just after that value. Everything seen so far is now on the left, so the left part's largest becomes the largest value seen.

## Questions that lead there

1. Show `question`. What makes one cut good? Which two numbers settle it?
2. How would you find the shortest good left part with no cleverness at all? Show `each-cut`, then step through it.
3. How many values does each test read? What is that for 100,000 values?
4. Look at the 1 at position 3. Which cuts does it spoil, and why?
5. So when must a value join the left part? When can it stay on the right?
6. Show `walk`, then step to the 7. It stays on the right. Why is it still worth remembering?
7. Step to the 1. What does the left part hold now, and what is its largest value?
8. Finish `walk`. How do we know the last cut is good, and that no shorter one is?
9. What if a value equals the left part's largest?

## Traps

- **Cutting at the first value that looks big enough.** Ask: "Could a small value come later?" Let them run `peak-trap`.
- **Keeping one maximum for both jobs.** Ask whether a value that stays on the right should raise the left part's largest. Let them run `forget-max-trap`.
- **Setting the left part's largest to the value that forced the move.** Ask what else is on the left. Let them run `dip-after-max`.
- **Moving the cut for an equal value.** Ask whether equal values may sit on both sides. Let them run `flat-run`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping the largest value seen so far in a loop.

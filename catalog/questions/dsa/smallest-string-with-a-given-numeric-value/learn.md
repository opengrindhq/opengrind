## Pattern

Greedy: start from the smallest possible string, then place the spare points where they do the least harm.

## Key insight

Every letter is worth at least 1, so only `k - n` points are spare. Dictionary order is decided at the first position that differs, so each spare point belongs as late in the string as it fits. A letter can take 25 of them before it is `z`.

## Questions that lead there

1. Show `question`. Both strings have the same total. Which one comes first, and which position decides it?
2. How would you find the answer with no cleverness at all? Show `in-order`, then step through it.
3. Why did every string that starts with `aa` fail? Could you have known without trying them?
4. If two letters come later, what is the smallest total they can hold, and the largest? Show `front`, then step through it.
5. If every letter is `a`, what is the total, and how many of the `k` points are spare?
6. Which letter can grow with the least harm to the order? How much can it take? Show `spare`, then step through it.
7. The last letter is `z` and points are left. Where do they go now?
8. Can any other string with this total come earlier? Show `why`, then step through it.
9. What does the string look like when `k` equals `n`? When it equals `26 * n`?

## Traps

- **Giving the spare points to the first letters.** Ask: "Which letter decides the order of two strings first?" Show the picture front-first, then let them run `front-filled`.
- **Handing out all k points.** Ask: "If the last letter takes everything, what is each earlier letter still worth?" Show the picture no-reserve, then let them run `tight-sum`.
- **Letting a letter take 26 spare points.** It already holds 1, so z is only 25 away. Let them run `front-filled`.

## Prerequisites

- Letters as numbers: `a` is 1, `z` is 26.
- Dictionary order, and which position decides it.

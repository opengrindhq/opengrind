## Pattern

Compare two strings position by position, then decide what a single swap can explain.

## Key insight

A swap changes only the two positions it picks. So the positions where the strings differ name the only swap worth testing, and its two letters must cross over. No difference means the strings are already equal. One difference, or three or more, can't be fixed by one swap.

## Questions that lead there

1. Show `question`. When is the answer true without any swap?
2. How would you find a swap that works, with no trick at all? Show `every-swap`, then step through it. How many swaps are there for 100 letters?
3. Does it matter which of the two strings you swap in?
4. How many positions of `s1` can one swap change? What happens to all the others?
5. So which positions must the swap pick? Show `crossing`, then step through it.
6. At the last step, which letter lands at each listed position? What must `s2` have there?
7. Two other strings also differ at two positions. Is that enough? Show `no-crossing`, then step through it.
8. What if a third position differs? Show `too-many`, and ask why the white letters are never compared.
9. Can one swap fix one difference? What does swapping two equal letters change?
10. How many positions does the list ever hold, and what does the walk cost?

## Traps

- **Counting the differences only.** Ask: "Would one swap turn abcd into axcy?" Let them run `not-crossed`.
- **Forgetting that equal strings need no swap.** Ask what the code says for two strings that already match. Let them run `all-equal-same`.
- **Checking only the letter at the first listed position.** It can land where it should while the other letter doesn't. Ask where that other letter lands. Let them run `half-crossed`.
- **Ignoring a third difference.** The first two may cross over while a later position still differs. Let them run `crossed-plus-third`.
- **Letting one difference pass.** Ask which swap changes only one position. Let them run `one-letter-differs`.

## Prerequisites

- Reading the letter at a position of a string.
- Walking two strings together with one loop.

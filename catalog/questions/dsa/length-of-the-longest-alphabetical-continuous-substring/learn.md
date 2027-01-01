## Pattern

A single pass that keeps the length of the stretch ending at the current letter. It is a sliding window whose left end jumps to the current letter at each break.

## Key insight

The longest stretch ending at a letter depends only on the letter before it. If this letter is exactly one step later, the stretch grows by one. Otherwise it starts again at 1.

## Questions that lead there

1. Show `question`. Where are the breaks between stretches, and how can you tell?
2. How would you find the longest stretch with no cleverness at all? Show `every-substring`, then step through it.
3. Which letters get read again and again there?
4. Suppose you know the longest stretch ending at `y`, and the next letter is `z`. How long is the longest stretch ending at `z`?
5. The next letter after `d` is `x`. Can any alphabetical substring hold both of them?
6. So what do you need to remember as you move along? Show `one-scan`, then step through it.
7. At `x`, which substrings does one comparison rule out?
8. What should the count be just after a break, and why isn't it 0?
9. When do you save the best length?

## Traps

- **Counting any rise.** Ask: "Is the letter c one step after a?" Let them run `trap-increasing-gaps`.
- **Going back to 0 after a break.** Ask which letter starts the new stretch. Let them run `example-1`.
- **Letting the alphabet wrap around from z to a.** Let them run `no-wrap-ends`.
- **Saving the best only when a stretch breaks.** Ask what happens to a stretch that reaches the end of the string. Let them run `break-in-middle`.
- **Looking at the count only at the end of the string.** Let them run `example-3`.

## Prerequisites

- Reading a string one letter at a time.
- Taking the difference of two letters' character codes.

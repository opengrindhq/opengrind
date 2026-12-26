## Pattern

One pass with a stack of kept letters: each new letter either pairs with the top and both go, or it is kept on top.

## Key insight

A removal only brings together the last letter kept and the next letter read. So the top of the stack is the only letter a new one can pair with, and every new pair is seen the moment it forms.

## Questions that lead there

1. Show `question`. Which pairs touch now, and what is left after you remove them?
2. What if you just do what the question says, one removal at a time? Show `search-again`, then step through it.
3. The A and the B were apart at first. What brought them together?
4. Could removing one pair ever break another? What does that say about the order of the removals?
5. Which letters does each new search read again for nothing?
6. Now read only once. A pair has just gone: which two letters touch?
7. So which one of the letters you kept can the next letter pair with?
8. What do you need to do quickly with that letter? What structure lets you? Show `one-pass-top`, then step through it.
9. Can a B that was kept ever go later? What about the letters under it? Show `stuck-for-good`, then step through it.
10. Would it do to compare each letter only with the next one in the string? Show `never-looks-back`, then step through it.

## Traps

- **One pass that never looks back.** Ask: "After the A and B go, what stands beside the C?" Let them run `cabd-chain`.
- **Counting the pairs in the original string.** Ask: "How many pairs touch at the start, and how many go in the end?" Let them run `cd-inside-ab-inside-cd`.
- **Comparing with the first kept letter instead of the top.** Ask: "Which kept letter does the D touch?" Let them run `aacdbb-chain`.
- **Accepting a pair in either order.** Ask: "Is BA a pair under the rules?" Let them run `reversed-ab`.
- **Reading the top when nothing is kept.** Ask: "What is on top when the first letter arrives?" Let them run `one-letter`.

## Prerequisites

- Strings and one pass over their letters.
- A list you can add to and take from at one end.

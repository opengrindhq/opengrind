## Pattern

One pass with a stack of kept letters: each new letter either cancels with the top or goes on it.

## Key insight

A cancel only joins the last letter kept with the next letter read. So the top of the stack is the only letter a new one can cancel with, and every new pair is seen the moment it forms.

## Questions that lead there

1. Show `question`. Which letters can cancel first, and what stands side by side afterwards?
2. What if you just do what the question says, one pass after another? Show `pass-after-pass`, then step through it.
3. The two `m`'s were apart at first. What made them neighbours, and why did the first pass miss them?
4. How many passes could 100,000 letters need?
5. Now read only once. A pair has just cancelled: which two letters meet?
6. So which one of the letters you kept can the next letter cancel with?
7. What do you need to do quickly with that letter? What structure lets you? Show `kept-on-stack`, then step through it.
8. After the `n`'s go, how does the stack know that an `m` is waiting?
9. What if the same letter is on the stack, but not on top, as in `aba`?
10. What happens to the third of three equal letters? Show `three-in-a-row`, then step through it.
11. Would it do to compare with the letter just before, in the string? Show `compared-with-input`, then step through it.

## Traps

- **One pass that never looks back.** Ask: "After the nn cancels, what stands beside the first m?" Let them run `cascade-trap`.
- **Dropping one letter of a pair.** Ask: "Does the other letter of the pair go too?" Let them run `nested-pair-trap`.
- **Reading the top of an empty stack.** Ask: "What is on top when everything so far has cancelled?" Let them run `double-pairs`.
- **Dropping the whole run.** Ask: "If three equal letters stand in a row, how many stay?" Let them run `kaaak-run`.

## Prerequisites

- Strings and one pass over their letters.
- A list you can add to and take from at one end.

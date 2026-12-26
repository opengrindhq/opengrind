## Pattern

Compare the input with each of the few results that are allowed. Here there are only two, and they are opposites.

## Key insight

The two alternating patterns hold opposite characters at every position. So each character of `s` matches one and mismatches the other. If `s` has `m` mismatches with one pattern, it has `n - m` with the other.

## Questions that lead there

1. Show `question`. If the finished string starts with 0, what must the second character be? And the third?
2. So how many different finished strings are there for a given length?
3. Pick one of them. Which characters of `s` must you flip to reach it, and which must you leave?
4. Show `both-patterns`, then step through it. How many red cells does each column get, and why?
5. Hide the lower pattern. How could you still tell how many red cells it has?
6. Which of the two counts do you return?
7. What if you had checked one pattern only? Show `starts-with-zero-only`, then step through it.
8. Would counting equal neighbours give the same answer? Show `one-flip-two-pairs`, then step through it.
9. Could the finished string follow one pattern at first and the other later? What happens where it switches?

## Traps

- **Checking one pattern only.** Ask whether the finished string has to start with 0. Show the picture of the code that checks one pattern, then let them run `single-one`.
- **Counting equal neighbours.** Ask how many pairs one character sits in. Show the picture with the crossed pairs, then let them run `adjacent-count-trap`.
- **Thinking that count is only ever too high.** Ask how many equal pairs "1001" has, and how many flips it needs. Let them run `example-3`.

## Prerequisites

- Reading a string by position.
- Telling even positions from odd ones with the remainder.

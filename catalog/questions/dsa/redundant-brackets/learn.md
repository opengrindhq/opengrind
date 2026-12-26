## Pattern

A stack that reduces each pair of brackets as it closes: read the string once, and leave one stand-in for each finished pair.

## Key insight

An inner pair always closes before the pair around it. Once it is replaced by a stand-in, a closing bracket finds only what is directly inside its own pair.

## Questions that lead there

1. Show `question`. Both pairs have the `*` between their brackets. Which pair is it directly inside?
2. What makes a pair redundant? What can such a pair hold?
3. Say you check one pair at a time, walking from its opening bracket to its closing one. What gets read again and again when pairs sit inside each other?
4. Two pairs are open. Which one does the next closing bracket belong to?
5. When a pair has been checked, what does the pair around it still need to know about it?
6. Where would you keep the characters that aren't finished, so the newest open pair is easy to reach? Show `one-pass`, then step through it.
7. Which pair is redundant in the first example, and what does its closing bracket find? Show `doubled-pair`, then step through it.
8. Could one note, "an operator has been read", do the same job? Show `one-note`, then step through it.

## Traps

- **One note for the whole string.** Ask whether the operator they saw is inside this pair. Let them run `pair-after-sum`.
- **Calling every double closing bracket redundant.** Ask what the outer pair holds besides the inner one. Let them run `example-2`.
- **Leaving the opening bracket on the pile.** Ask where the next closing bracket will stop. Let them run `example-2`.
- **Letting an inner operator count for the outer pair.** Ask which pair the `*` is directly inside. Let them run `example-1`.
- **Expecting a pair every time.** Ask what the answer is with no brackets. Let them run `min-no-brackets`.

## Prerequisites

- Stacks: push, pop and reading the top.
- How brackets match: a closing bracket belongs to the newest open one.

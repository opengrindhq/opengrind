## Pattern

Breadth-first search in rounds that notes every way into each word, then a walk back along the notes to build every shortest chain.

## Key insight

All the words that reach a word in its first round give equally short chains, so note them all. Each noted word is one round nearer the start, so every walk back from the end word is a shortest chain.

## Questions that lead there

1. Show `question`. Why are there two answers here, and what do they share?
2. How would you find every chain with no cleverness at all? Show `every-chain`, then step through it.
3. In `every-chain`, both branches reach the end word. Which one do we return, and when could the search first know that?
4. What order of visiting words tells you how near each word is the first time you see it?
5. Show `rounds`, then step until `cat` is taken. `hat` is one letter away. Why not go on to it?
6. Step to `bot`. `cot` has been reached already in this round. Is the way through `bot` any longer? What should we note?
7. So when should a word be marked as seen: when it is first reached, or when the round ends?
8. The search has reached the end word. How do the notes give you a chain? Show `walk-back`, then step through it.
9. What happens where a word was reached by two others? Can any walk back get stuck, or come out longer?

## Traps

- **Keeping one parent.** Ask: "Can a word lie on two chains of the same length?" Let them run `diamond`.
- **Marking a word as seen too soon.** Ask what a second word in the same round would find. Let them run `diamond`.
- **Keeping longer chains.** Ask: "Is every chain the search finds the same length?" Let them run `detour-trap`.
- **Same-round neighbours.** Ask whether two words reached in the same round can be parents of each other. Let them run `same-round-neighbours`.
- **Missing end word.** Ask: "Must the end word be in the list?" Let them run `end-missing`.

## Prerequisites

- Breadth-first search, one round at a time.
- Maps and sets for looking up a word quickly.
- Recursion that tries each choice and steps back.

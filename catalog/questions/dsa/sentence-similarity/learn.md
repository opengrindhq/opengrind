## Pattern

Two lists compared position by position, with a hash set that says which differences are allowed.

## Key insight

A position needs only one question: are these two words listed together, in either order? A set holding each pair both ways round answers it with one lookup, and it never links words through a third.

## Questions that lead there

1. Show `question`. Which positions match without looking at the list?
2. Two words at a position differ. What could still make that position match?
3. With a thousand words and a thousand pairs, what does it cost to read the whole list at every position?
4. What could hold the pairs so that one lookup is enough?
5. Suppose the set keeps each pair just as it is listed. Which position goes wrong? Show `one-way`, then step through it.
6. What should the set hold so that either sentence can have either word? Show `walk`, then step through it.
7. Fast is paired with rapid, and rapid with quick. Are fast and quick similar? Let them answer, then show `no-chain` and step through it.
8. What if one sentence is longer than the other? When should the code find out?

## Traps

- **Keeping each pair in one order.** Ask which sentence each word of the pair must be in. Let them run `reverse-pair`.
- **Following chains of pairs.** Ask which listed pair holds both words. Let them run `chain-of-two`.
- **Stopping at the shorter sentence.** Ask who checks the words left over. Let them run `length-mismatch`.
- **Ignoring letter case.** Cat and cat are different words here. Let them run `case-sensitive`.
- **Looking up identical words in the set.** A word is rarely listed with itself. Let them run `single-same`.

## Prerequisites

- Hash sets, and why a lookup takes constant time on average.
- Comparing two lists position by position.

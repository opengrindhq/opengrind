## Pattern

Two collections that match except for one item. Pair every item with its partner, and the one without a partner is the answer.

## Key insight

Fold every letter's code into one running number with exclusive-or. A letter and its partner flip the same bits twice, which undoes them. Only the added letter's bits are left.

## Questions that lead there

1. Show `question`. Which letters of t have a partner in s, and how many don't?
2. Would it be enough to look for a letter of t that s doesn't have? When would that fail?
3. How could you put every letter next to its partner? Show `sorted-middle`, then step through it.
4. At the first position that differs, why is the letter of t the added one?
5. What if no position differs? Show `sorted-end`, then step through it.
6. Sorting was only there to bring partners together. Suppose you keep one number, and each letter flips some of its bits. What should a letter's partner do?
7. Which bits should a letter flip, so that folding it into 0 gives the letter's own code?
8. Show `flip-bits`, and step up to the first crossed-out pair. What did the second a do to `result`?
9. Step to the end. Which row is not crossed out, and why does `result` hold exactly its bits?
10. b was read three times. Why is that no problem?

## Traps

- **Looking only for a new letter.** Ask: "What if the added letter is one that s already has?" Let them run `added-repeat`.
- **Stopping the sorted walk at the end of s.** Ask what the loop finds when the added letter sorts after all of s. Let them run `added-largest`.
- **Starting the running number at the code of the first letter of s.** Ask what it starts at when s has no letters. Let them run `empty-s`.
- **Starting the running number at 1.** Ask what would undo the bit it started with. Let them run `one-letter`.

## Prerequisites

- Strings, and the number that stands for each character.
- Numbers in binary.
- Updating one running value in a single pass.

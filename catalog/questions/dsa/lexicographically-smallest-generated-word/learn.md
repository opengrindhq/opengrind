## Pattern

Greedy on a string: fix what has no choice, start the rest at the smallest letter, and repair each broken window as far right as possible.

## Key insight

When an `F` window spells `str2`, change its last free letter to `b`. Every letter before it keeps its value, so the word grows as little as it can.

## Questions that lead there

1. Show `question`. What does each clue say about its three places?
2. Which clues leave you no choice at all? What could go wrong when two of them overlap?
3. What would you put in the free places first, if you want the smallest word?
4. How would you find the answer with no cleverness? Show `fillings`, then step through it.
5. How many fillings are there with 20 free letters? With 10,000?
6. An `F` window spells `str2`. Which letters in it are you allowed to change?
7. What if you change the first free one? Show `too-early`, then step through it, and compare the word with the answer above it.
8. Which one should change, then, and to what letter? Show `break-last`, then step through it.
9. In `break-last`, why did the second clue need no change?
10. Could a smaller word keep an `a` where we wrote a `b`? What would that window spell?

## Traps

- **Changing the first free letter.** Ask which comes first in the dictionary, ab or ba. Let them run `lone-false`.
- **Scanning the clues from right to left.** Each window then gets a b of its own, when one could have broken them all. Let them run `all-false-aaa`.
- **Writing over a pinned letter.** Two `T` clues can want different letters in one place. Let them run `clash`.
- **No free letter left.** An `F` window can be pinned from end to end. Ask what to return. Let them run `boxed-in-false`.

## Prerequisites

- Comparing two strings in dictionary order.
- Looking at every stretch of a fixed length in a string.
- Saying why a greedy choice is safe, at least informally.

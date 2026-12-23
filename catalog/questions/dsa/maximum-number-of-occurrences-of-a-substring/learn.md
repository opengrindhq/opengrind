## Pattern

A fixed-size sliding window, with a hash map that counts the pieces it sees.

## Key insight

Every copy of a longer piece has a copy of its first letters inside it, at the same start. Those first letters are also allowed, since they can't hold more different letters. So the shortest allowed length always has a piece that does at least as well, and it is the only length to count.

## Questions that lead there

1. Show `question`. Which pieces of this string are allowed? Is `cab` one of them?
2. How would you find the answer with no cleverness? Show `every-size`, then step through it.
3. Which row found the best count? Did a longer row ever beat it?
4. Take `abab`. Where does it start in the string? Show `first-letters` up to every copy of abab.
5. Now look at its first three letters. Where does `aba` start? Show every copy of aba.
6. Can a longer piece ever appear more often than its own first letters?
7. If the longer piece has few enough different letters, do its first letters too?
8. So which lengths are worth counting? Show `shortest-size`, then step through it.
9. When `cab` is not allowed, why can the longer pieces from the same start go too?

## Traps

- **Exactly at the limit.** Ask whether a piece with exactly `max_letters` different letters is allowed. Let them run `strict-cap`.
- **Longest is best.** Ask whether a longer piece can ever appear more often than its first letters. Let them run `shorter-size-wins`.
- **Overlapping copies.** Ask how many times bb appears in bbbbb, counting every start. Let them run `overlap-run`.
- **Every length.** Ask how many passes over the string it takes to check lengths 1 to 26. Compare that with one length on `alphabet-repeat`.

## Prerequisites

- Sliding a window of fixed size along a string.
- Counting with a hash map.
- Counting the different letters in a short piece.

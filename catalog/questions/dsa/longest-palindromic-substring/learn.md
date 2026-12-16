## Pattern

Expand around each centre. Start at every middle and grow outward, one pair of letters at a time, while the two letters match.

## Key insight

A palindrome stays one when you take off both end letters. So one comparison settles each step outward, and the first pair that differs rules out every longer piece with the same middle. A middle is a letter or the gap between two letters.

## Questions that lead there

1. Show `question`. Find a piece that reads the same both ways. How did you check it?
2. How would you find the longest with no cleverness at all? Show `pieces`, then step through it.
3. About how many pieces does a string of 1,000 letters have, and what does reading one cost?
4. You know `bb` is a palindrome. How much work is it to check `abba`? Show `grow`, then step to where a pair matches.
5. The two letters just outside a piece differ. What does that say about every longer piece with the same middle? Step on to a red pair.
6. What is the middle of `bab`? What is the middle of `abba`?
7. So how many middles does a string of n letters have? Show `centres`, then step through it.
8. On which slanted line does a piece lie, and can it lie on two? So can the longest be missed?
9. When the loop stops, where are `left` and `right`? Where does the piece start, and how long is it?

## Traps

- **Letters only.** Ask: "What is the middle of abba?" Let them run `letter-then-gap`, then `even-center-trap`. Show the letters-only picture and step to the end.
- **Only the start of the string.** Ask: "Must the longest palindrome begin at the first letter?" Let them run `best-inside-trap`.
- **Off by one at the end.** The loop stops on the pair that failed, so both positions are one step too far out. Let them run `digits-inside`.
- **Worrying about ties.** Ask whether either piece is a right answer. Let them run `ties-doubles`.

## Prerequisites

- Comparing the characters at two positions of a string.
- Two nested loops and what they cost.
- Taking a slice of a string from a start and a length.

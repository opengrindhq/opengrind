## Pattern

One pass that keeps only the two positions per letter that can break the rule.

## Key insight

If a letter's last lowercase copy is before its first capital, all its other pairs are in order too.

## Questions that lead there

1. Show `question`. Does `m` count here? Does `n`? Which copies did you look at to decide?
2. How would you check one letter with no cleverness at all? Show `every-pair`, then step through it.
3. How many orange pairs does it take to rule a letter out?
4. How many cells is that for 100,000 lowercase letters and 100,000 capitals?
5. Take one letter with many copies. Which lowercase copy is most likely to be in the wrong place?
6. Which capital is hardest to come before?
7. If those two are in order, can any other pair of that letter be wrong?
8. Reading left to right, when do you write a position down, and when do you leave the old one? Show `one-pass`, then step through it.
9. After the pass, how do you decide each letter? What if it has only one form?

## Traps

- **Keeping the first lowercase copy.** Ask: "What if there is another one after the capital?" Let them run `late-small-trap`.
- **Letting a later capital replace the first.** Ask which capital is the hardest to come before. Let them run `capital-repeats`.
- **Comparing without checking that both forms were seen.** A missing lowercase copy is stored as -1, which is before everything. Let them run `single-capital`.

## Prerequisites

- Reading a string once, with each character's position.
- Turning a letter into a slot from 0 to 25.

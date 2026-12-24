## Pattern

A greedy single pass: keep only the rising pair that is easiest to finish, and update it as better ones appear.

## Key insight

Of all the rising pairs seen so far, only the one with the lowest top matters. Any later value that finishes another pair finishes that one too. Two numbers are enough: the smallest value, and the lowest top of a pair.

## Questions that lead there

1. Show `question`. Can you find three values that rise? Do they sit side by side?
2. What's the slow but certain way? How many sets of three does it try for 500,000 values?
3. Pick one value as the middle. What must be true before it, and after it? Show `middle-value`, then step through it.
4. Do you need to know every smaller value before the middle? Which one would settle it? Show `both-sides`, then step through it.
5. Now you can't look ahead. You have read 5 and 8, so you wait for something above 8. Then you read 3 and 6. Which pair would you rather hold? Show `lower-pair`, and let them answer before the last stage.
6. So what is worth remembering about all the pairs so far? What do you need to spot a new pair?
7. Show `two-lines` and step up to the value 1. The first marker drops below the pair you hold. Is that pair still good?
8. Step to the end. Which three values rise? Is the first marker one of them?
9. What should happen when a value equals the first marker? Let them answer, then show `only-ties` and step through it.

## Traps

- **Looking only at neighbours.** Ask: "Must the three values sit side by side?" Let them run `trap-adjacent`.
- **Counting equal values as rising.** Ask: "Is 4, 4, 4 a rising three?" Let them run `trap-plateau`.
- **Moving the first marker only on a strictly smaller value.** A repeat then lands in the second marker. Let them run `equal-pairs`.
- **Clearing the second marker when the first one drops.** The pair already seen still counts. Let them run `low-after-pair`.
- **Stopping at the first rise.** A rise of two is not enough. Let them run `two-values-rising`.

## Prerequisites

- Walking a list once while keeping a running smallest value.
- Saying why one candidate can stand in for all the others.

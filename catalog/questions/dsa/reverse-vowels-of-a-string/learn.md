## Pattern

Two pointers from opposite ends, where each one steps over what must stay put and stops only on what must move.

## Key insight

The first and last vowels want each other's places. Swap them and both are finished, so what lies between is the same task, smaller.

## Questions that lead there

1. Show `question`. Which letters moved, and which stayed exactly where they were?
2. If you wrote the vowels down on their own, what would you do to that list?
3. How do they get back into the word without moving anything else? Show `refill`, then step through it.
4. What does that list cost when the string is 300,000 vowels?
5. Look at only the first vowel and the last vowel. Where does each one belong?
6. So what can you do with those two, without any list? Are they finished after that?
7. What is left to do after that swap? Show `swap-ends`, then step through it.
8. What should each end do when it is on a letter that isn't a vowel? Must the other end move too?
9. What if the two ends meet on a vowel? What if there are no vowels at all?
10. What goes wrong if the code only knows lowercase vowels? Show `missed-capital`, then step through it.

## Traps

- **Missing the capitals.** Ask: "Is `O` a vowel here?" Let them run `uppercase-vowels-trap`.
- **Moving both ends after a skip.** Ask: "Only one end is on a consonant. Should the other end move?" Let them run `gate-trap`.
- **Skipping with no check that the ends have met.** Ask what stops the skipping when there is no vowel. Let them run `no-vowels`: the left end runs off the string.
- **Swapping without checking again.** After skipping, the ends may have met or crossed. A swap then undoes an earlier one. Let them run `punctuation-kept`.
- **Sorting the vowels.** Ask: "Is the order reversed, or sorted?" Let them run `vowel-order-trap`.

## Prerequisites

- A string as a list of characters, and swapping two places in a list.
- A loop inside a loop, where both move the same position.

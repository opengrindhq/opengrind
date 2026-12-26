## Pattern

Brute force over pairs of positions: two loops, with a prefix check and a suffix check inside.

## Key insight

The rule is about two words at a time, and it is two plain checks: does the later word start with the earlier one, and does it end with it? The lists are short, so trying all the pairs is fast enough.

## Questions that lead there

1. Show `question`. Take the words at positions 0 and 1. What must be true for them to be a pair?
2. Now take positions 0 and 3. Which check passes, and which fails?
3. What if the earlier word is the longer one? Can either check pass?
4. How would you go through the positions so that each pair comes up once, with the earlier word first?
5. Show `ends`, then step through it. For each cross, which check failed?
6. How many pairs of positions do 50 words have, and how many letters does one pair cost to check?
7. Do we need anything faster than that?
8. What if you compared each word only with the next one? Show `next-only`, then step through it. Which pair does it miss, and why?

## Traps

- **Checking only the start.** Ask: "Can a word start another word and not end it?" Let them run `prefix-only-trap`.
- **Checking only the end.** Ask: "Can a word end another word and not start it?" Let them run `suffix-only-trap`.
- **Comparing only neighbours.** Ask: "Must the two words of a pair sit next to each other?" Let them run `gap-trap`.
- **Swapping the two words.** Ask: "Which word has to fit inside the other, the earlier or the later?" Let them run `order-trap`, where the short word comes second.
- **Matching in the middle.** Ask: "Is it enough that the later word contains the earlier one?" Let them run `middle-trap`.
- **Pairing a word with itself.** Ask: "Where should the inner loop begin?" Let them run `self-pair-trap`.

## Prerequisites

- Nested loops over positions.
- Checking whether a word starts or ends with another word.

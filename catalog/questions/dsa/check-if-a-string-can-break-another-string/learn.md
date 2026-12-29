## Pattern

Sort both sides, then compare them position by position. When things may be paired freely, matching earliest with earliest is the fairest test.

## Key insight

One position where a sorted string is behind rules it out for good. The letters up to there are too early for everything the other string has from there on, which leaves one partner too few.

## Questions that lead there

1. Show `question`. As the strings stand, does either one break the other?
2. You may rearrange both. So what really matters: the order, or who sits opposite whom?
3. For `s1` to break `s2`, what does the `f` of `s2` need?
4. Now the other direction. Several letters of `s2` may suit the `b`. Which one would you use up, and why? Show `match-each`, then step through it.
5. How many looks is that for 100,000 letters?
6. We always want the earliest letter that is late enough. How could we line the strings up so no search is needed?
7. At one position the letter of `s1` is earlier. Which direction does that rule out? What if the letters are equal? Show `walk`, then step through it.
8. Could a cleverer arrangement save a string that is behind at one position? Show `one-short`, and count the rows left for the columns.
9. When do we return `true`?

## Traps

- **Comparing the strings as given.** Ask what the word "rearrangement" allows. Let them run `example-4`.
- **Checking one direction only.** Ask who else could do the breaking. Let them run `one-way-trap`.
- **Asking for strictly later letters.** Ask what the rule says about two equal letters. Let them run `same-letter-twice`.
- **Comparing only the two ends.** Ask what happens in the middle. Let them run `near-miss`.
- **Letting the winner change from position to position.** One string must be level or later everywhere. Let them run `example-2`.

## Prerequisites

- Sorting a string's letters.
- Comparing letters by their place in the alphabet.
- Walking two lists with one index.

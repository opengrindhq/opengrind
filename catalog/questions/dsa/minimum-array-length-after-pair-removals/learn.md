## Pattern

Count how often the most common value appears, then see what it leaves over.

## Key insight

A removal always takes two different values, so the most common value can only pair with the elements that are not it. When it outnumbers all the others, the extra copies can never pair, and they are the answer. Otherwise everything pairs off except possibly one element.

## Questions that lead there

1. Which pairs are allowed to be removed? Does the order of removals matter?
2. Take one value that appears many times. How many removals can it take part in?
3. What does that limit mean when the other elements are fewer than its copies?
4. When the copies are not in the majority, what is left at the end?
5. Why does sorting the list make the counting easy?

## Traps

- **Parity only.** Let them run `majority-at-end`. Ask what happens to the 2s when there are five of them.
- **Pairing from the front.** Let them run `front-pairing-trap`. Ask which value is still left once the front pairs are gone.

## Prerequisites

- Reading a sorted list for runs of equal values.
- Counting occurrences with a map, or with a single scan of a sorted list.
- Integer division and what an odd length leaves behind.

## Pattern

Count the exact matches first, then match what is left by digit.

## Key insight

Exact matches (bulls) must be set aside before anything else, because a digit that is a bull cannot also be a cow. After that, the cows are the digits that both leftover strings share, and a digit can only be used as often as it appears in the smaller of the two leftover counts. Ten digits means ten counters, so one pass is enough.

## Questions that lead there

1. Which positions are bulls, and what does that leave for the cows?
2. If the secret has two 1s and the guess has three 1s, how many cows can the 1s make?
3. Why must the bulls be removed before counting the cows?
4. What do you need to know about each digit in each leftover string?
5. Can you count all of that in one pass with only ten counters?

## Traps

- **Counting every shared digit.** Ask whether a bull is also counted as a cow. Let them run `forgot-bulls`.
- **Letting one secret digit pay for many guess digits.** Ask how many times one digit in the secret can be used. Let them run `guess-repeats`.

## Prerequisites

- Strings and indexing by position.
- Counting with an array of ten slots, one per digit.

## Pattern

One stack of waiting indices for each letter, so the nearest partner is always on top.

## Key insight

Indices join a letter's list in order, so the last one on it is the nearest to where we stand. The nearest unmarked mirror is the end of the mirror's list, with no search.

## Questions that lead there

1. Show `question`. Which letter does `z` pair with? Which does `y` pair with?
2. In `aabzyzz`, which index does the first `z` take, and what does that add?
3. How would you find each partner with no cleverness at all? Show `look-back`, then step through it.
4. What does the last `z` look at, and what does it find? How many looks could 100,000 letters need?
5. Which of the indices it looked at could never have been the partner?
6. If you wrote down only the indices worth looking at for each letter, in what order would they stand?
7. Which one on that list is the nearest to the current letter?
8. What happens to the list when that index is taken? What if the list is empty? Show `waiting`, then step through it.
9. How many times can one index join a list, and how many times can it leave?

## Traps

- **Taking the oldest index.** It is the farthest partner. Ask: "Two indices wait on the list. Which is closer?" Let them run `nearest-not-first`.
- **Adding the current index even after it paired.** It is marked, so it must not wait. Let them run `example-3`, where the last letter must find no partner.
- **Marking only the current index.** The partner must go too, or it is used twice. Let them run `example-1`.
- **One shared list for all letters.** Another letter can stand on top of the partner. Let them run `shuffled-run`.
- **A 32-bit total in C++ or Java.** Ask how big the score gets when one half of the string pairs with the other half. Let them run `two-blocks-large`.

## Prerequisites

- Adding to and taking from the end of a list.
- Turning a letter into a number from 0 to 25.

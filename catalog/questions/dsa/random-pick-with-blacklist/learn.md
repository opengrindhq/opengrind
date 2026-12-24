## Pattern

Draw from exactly as many values as there are free ones, and give each bad draw a fixed free value to return instead.

## Key insight

Draw from 0 to `n - k - 1`, where `k` is the length of the blacklist. The blacklisted values among those draws are exactly as many as the free values past them. Match them one to one, once, and every free value is the answer for exactly one draw.

## Questions that lead there

1. Show `question`. Which values may a pick return, and how likely must each one be?
2. What is the simplest way to avoid the blacklist? Show `redraw`, then step through it.
3. Why is that fair? How many draws does a pick need when only one value in 100,000 is free?
4. How many free values are there? If a pick may draw only once, how many values should the draw choose from? Show `counts` up to the draws.
5. Which of those draws are a problem? Show the next part of `counts`.
6. Where are the free values that no draw reaches yet, and how many are there? Show the last part of `counts`.
7. How would you match the two groups? What must the search for a stand-in skip? Show `pair`, then step through it.
8. What does one pick do now? Show `pick`, then step through it.
9. Why is every free value equally likely?
10. What if a blacklisted draw just moved up to the next free value? Show `next-free`.

## Traps

- **Taking a stand-in without checking it.** The values past the draws can be blacklisted too. Let them run `remap-trap`.
- **Falling back to a fixed value.** Ask what happens when that value is blacklisted. Let them run `fallback-trap`.
- **Drawing from one value too few.** Ask how many draws there must be for each free value to have one. Let them run `remap-trap`.
- **Moving up to the next free value, going round at the end.** Every answer is allowed, so checking the answers can't show the problem. Ask them to count how many draws lead to each value.
- **Walking all the values from 0 up to n.** Ask how long that takes when n is a billion. The blacklist is all we need to read.

## Prerequisites

- Drawing a uniform random integer from a range.
- Hash sets and hash maps: finding a key in one step on average.

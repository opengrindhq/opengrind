## Pattern

Simple arithmetic: replace a loop that counts full groups with a division that drops the remainder.

## Key insight

Only paid items earn free ones. So one division counts the paid items, one more counts the free ones, and nothing follows after that.

## Questions that lead there

1. Show `question`. Forget the bonus for a moment. How many items do these coins pay for, and what is left over?
2. How would you work out the total by acting it out, one purchase at a time? What would you need to keep count of?
3. Show `one-by-one`, then step through it. Why does the third item bring a free one, and the fifth doesn't?
4. How many passes does that loop make with a billion coins and a price of 1?
5. Look at the coins in rows. What does each full row stand for? Can you count the full rows without filling them one at a time?
6. Now look at the paid items in rows. What does each full row give you?
7. Show `two-counts`, then step through it. Why can we stop after the second division?
8. What if somebody feeds the free item back in as a paid one? Show `free-reused`, then step through it.

## Traps

- **Letting free items earn more.** Ask: "Which coins paid for that item?" Let them run `chain-trap`.
- **Rounding to the nearest number.** Ask whether part of an item can be bought. Let them run `uneven`.
- **Keeping the one-at-a-time loop.** Ask how many passes it makes when items cost 1 coin. Let them run `max-corner`.

## Prerequisites

- Division with a remainder, and how your language drops it.
- A `while` loop with a few counters.

## Pattern

Searching for the smallest answer that passes a yes-or-no check, where the check only gets easier as the answer grows.

## Key insight

For a given time, you can count the trips done by every bus in one pass. That count never drops as time rises, so the least time that reaches the target can be found by halving a range, not by trying every minute.

## Questions that lead there

1. If you were given a time, how would you count the trips finished by then?
2. As time goes up, does the count go up, down, or stay the same?
3. What is the smallest time that could possibly work, and what is a time that surely does?
4. Given a time that works and one that doesn't, which half of the range do you keep after testing the middle?
5. How many halvings does that take to reach one answer?

## Traps

- **Assuming the fastest bus does everything.** Ask how the other buses change the count. Let them run `fastest-alone-trap`.
- **Requiring strictly more trips.** Ask whether the count can equal the target at the answer. Let them run `strict-trap`.
- **Using a 32-bit integer.** Ask how large the answer can get with one slow bus. Let them run `value-limits-one`.

## Prerequisites

- Integer division and counting with it.
- Binary search over a range of integers, and what its boundaries mean.

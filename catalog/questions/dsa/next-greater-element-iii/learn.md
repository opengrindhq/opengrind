## Pattern

Rewrite a number's digits by making one small change that still makes the number go up, then tidy up the digits after that change.

## Key insight

Only the rightmost place that can be raised is worth changing. Changing a place further left moves the number up more, but the smallest larger number always keeps the longest possible prefix of the original digits. Once the place is picked, the digits after it should be as small as possible, so they go in ascending order.

## Questions that lead there

1. Which digit of the number, if raised a little, changes the number the least?
2. Read the digits from the right. Where does the sequence first stop going down?
3. Which digit to the right of that place should trade places with it, and why the smallest one that is still bigger?
4. What order should the digits after that place end up in?
5. What happens if the new number is bigger than the largest 32-bit integer?

## Traps

- **Swapping with the first larger digit.** Ask: "In 132, which digit to the right of the 1 should trade with it?" Let them run `swap-not-adjacent`.
- **Looking only at the last two digits.** Ask whether the place to change is always next to the end. Let them run `last-pair-trap`.
- **Forgetting the 32-bit limit.** Ask what the next arrangement of 1999999999 is. Let them run `all-nines-overflow`.
- **Repeated digits.** When digits repeat, the rule still holds. Let them run `carry-into-tail`.

## Prerequisites

- Reading a number as a list of digits.
- Reversing part of a list.
- Comparing values by position from the right.

## Pattern

Split a rule about four picks into two halves, then count one half in a hash map while sweeping the other.

## Key insight

Dividing both products by `nums[q] × nums[r]` leaves `nums[p] ÷ nums[q]` on one side and `nums[s] ÷ nums[r]` on the other. Each half can be counted alone, and equal quotients multiply their counts.

## Questions that lead there

1. Show `question`. Which two products are compared here, and which indices sit unused between the picks?
2. How would you count the choices with no cleverness at all? Show `every-choice`, then step through it.
3. How fast does the number of choices grow as the array gets longer?
4. In that grid, what does a row fix, and what does a column fix?
5. The product rule mixes the two sides. Can you rearrange it so `p` and `q` are on one side, and `r` and `s` on the other?
6. If a quotient was seen twice on the left and three times on the right, how many choices is that?
7. Fix `r`. Which values of `q` may already be in the left tally? Show `match-sides`, then step through it up to `r = 4`.
8. When `r` moves one place, which left pairs are new? Step on to the end.
9. Why is every choice counted exactly once?

## Traps

- **Adding the pairs for q = r - 1 before the lookup.** Ask: "Which index lies between q and r now?" Let them run `all-equal-seven`: it returns 5, not 1.
- **Starting s at r + 1.** Ask how far s must be from r. Let them run `gap-trap`.
- **Whole-number division.** Ask what 1 ÷ 2 and 1 ÷ 3 become. Let them run `typical-ten`: it returns 10, not 8.
- **Adding one for each match instead of multiplying the counts.** Ask how many left pairs share that quotient. Let them run `four-choices-work`.
- **A 32-bit total.** Ask how large the answer gets when every value is equal. Let them run `all-top`.

## Prerequisites

- Hash maps that count how often a key was seen.
- Rearranging an equation by dividing both sides.
- Nested loops and their cost.

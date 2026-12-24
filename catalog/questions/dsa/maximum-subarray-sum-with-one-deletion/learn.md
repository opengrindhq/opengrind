## Pattern

Dynamic programming over the end of the part, with one running sum for each state: nothing deleted yet, or one value deleted.

## Key insight

If a part ending here has lost a value, that value is the newest one or an earlier one. Delete the newest, and what is left is the best part with nothing deleted from one place earlier. Otherwise the newest value joins the best part that already had a deletion.

## Questions that lead there

1. Show `question`. If the marked part is picked, is a deletion worth it? Which value would you delete?
2. How would you find the best sum with no cleverness at all? Show `every-part`, then step through it.
3. Roughly how much work is that for 100,000 values?
4. Forget the deletion for a moment. Of all the parts that end at this value, how do you get the best from the best one place earlier?
5. Now one value is deleted from a part that ends here. Which value could it be? Show `two-cases` one row at a time.
6. In each case, which sum from one place earlier do you need?
7. So how many sums must you keep for each place? Show `walk`, then step through it.
8. At the -7 in `walk`, why is it fine that the -3 comes back?
9. What should the two sums be at the very first value?

## Traps

- **Ignoring the deletion.** Ask: "If the -7 were removed, what would the best part be?" Let them run `deletion-pays`.
- **Deleting from the best part found without deletions.** That part may be a single value, while a longer part with a hole is better. Let them run `dip-in-the-middle`.
- **Updating the sum with nothing deleted first.** The value they meant to delete is then already in it. Let them run `repeated-five`.
- **Letting everything be deleted.** Ask: "Can the result be empty?" Let them run `all-negative-pair`.

## Prerequisites

- The best sum of a part that ends at each place, in one pass.
- Keeping more than one running value at once, one for each state.

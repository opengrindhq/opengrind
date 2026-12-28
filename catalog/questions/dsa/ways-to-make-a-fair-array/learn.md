## Pattern

Prefix and suffix sums, kept separately for even and odd positions, in one pass.

## Key insight

Removing a value moves every later value one place left, so those values switch between even and odd. Values before it stay put. So the new even sum is the even total before plus the odd total after, and the new odd sum is the odd total before plus the even total after.

## Questions that lead there

1. Show `question`. What do blue and orange mean here? If you remove the first value, which values change position?
2. How would you count the fair removals with no cleverness? Show `rebuild`, then step through it.
3. How many additions is that for 100,000 values?
4. Take one removal. Which values keep their colour, and which switch? Show `switch-sides`, then step through it.
5. Why does every value after the cross switch, and never only some of them?
6. So which four totals are enough to know both new sums?
7. You know the even and odd totals of the whole list, and the totals before `i`. How do you get the totals after `i`? What happens to the value at `i` itself?
8. Which two totals make the new even sum? Show `one-pass`, then step through it.
9. When should the value at `i` join the totals before it: ahead of the comparison, or after it?
10. What if you add the two even totals together instead? Show `no-switch`, then step through it.

## Traps

- **Letting the later values keep their side.** Ask: "After the removal, where does the next value stand?" Let them run `shift-trap`.
- **Taking the removed value from the wrong total.** Always subtracting it from the even total fails when it stands at an odd position. Let them run `mirror-three`.
- **Adding the value to the totals before the comparison.** Then the removed value is still counted. Let them run `mirror-three`.
- **Treating one value as a special case that gives 0.** Ask: "What are the two sums of an empty list?" Let them run `single-value`.

## Prerequisites

- Arrays and a single pass over them.
- Even and odd positions, using the remainder after dividing by 2.
- Keeping a total while you walk through a list.

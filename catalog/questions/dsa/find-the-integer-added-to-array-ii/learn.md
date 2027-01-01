## Pattern

Sort both lists, try the few shifts that can work, and check each with two pointers.

## Key insight

Adding the same integer keeps the order, so the smallest value left becomes the smallest value of `nums2`. With two deletions, only the first three sorted values can be the smallest left. That leaves three shifts to check.

## Questions that lead there

1. Show `question`. What are the two things we don't know?
2. Suppose I tell you which two values are deleted. How do you find the shift?
3. Add the same integer to every value. Does their order change? So where does the smallest value left end up?
4. How would you solve it by trying every pair of deletions? Show `every-deletion`, then step through it.
5. How many pairs is that for 200 values?
6. Look at the full grid. How many different shifts are in it?
7. After two deletions, which values of `nums1` can be the smallest one left? Show `three-starts`, then step through it.
8. Now take one shift. Both lists are in order. How do you check it in one pass, without choosing the deletions first?
9. A shifted value is smaller than the one `nums2` needs next. Can it match anything later? Show `walk`, then step through it.
10. All of `nums2` is matched. How many values of `nums1` are left over, and why?
11. Two shifts work on this example. Which one do you return?

## Traps

- **Returning the first shift that works.** The first start gives the largest shift. Ask: "Could a smaller one work too?" Let them run `example-4`.
- **Returning the smallest shift without checking it.** Ask whether the other values line up. Let them run `trap-smallest-shift`.
- **Assuming the smallest value of the longer list always survives.** Ask what happens if it is one of the two deleted. Let them run `example-1`.
- **Comparing position by position after the start.** A deleted value can sit between two that stay. Let them run `typical-mixed`.

## Prerequisites

- Sorting a list, and what it costs.
- Walking two sorted lists in one pass.

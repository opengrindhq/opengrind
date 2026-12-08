## Pattern

Find the cut points from the left, one at a time, by tracking a running total.

## Key insight

Each part must be a third of the total. So the first cut belongs at the earliest point where the running sum is that third. Once it is made, the same rule gives the second cut, and whatever is left is the last part.

## Questions that lead there

1. If three parts are equal, what is the total in terms of one part?
2. Where could the first cut go?
3. Why is the earliest possible first cut never worse than a later one?
4. After the first cut, what should the running sum be aimed at?
5. Why must the last element never be a cut?

## Traps

- **Any order.** Ask: "Which comes first, the one-third point or the two-thirds point?" Let them run `trap-any-order`.
- **Two hits.** Ask: "Two running sums equal a third. Does that give three equal parts?" Let them run `trap-two-hits`.
- **A cut on the last element.** Ask: "If the running sum hits the target on the very last element, what is left for the third part?" Let them run `trap-last-cut`, where the total is 0 and the last element would be counted as a cut, leaving the third part empty.

## Prerequisites

- Running sums over an array.
- Why an integer total must divide by 3 before a split is possible.

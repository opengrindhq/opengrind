## Pattern

Put the values in order, then settle them one at a time, each taking the lowest spot it can.

## Key insight

Once the values are in order, every value only has to sit above the spot the value before it took. Taking the lowest such spot is never worse: it leaves more room above for the values still to come. The answer is the total distance the values travel.

## Questions that lead there

1. In a run of four equal values, which copy should move first, and how far does it need to go?
2. After one value moves up, can it land on a spot another value needs?
3. If the values are in order, does a value that is already unique ever need to move?
4. Could taking a higher spot now ever help a value that comes later?
5. Why can a single value never need to go down?

## Traps

- **Bumping once.** Ask: "Your bumped value lands on 2. What happens to the other 2?" Let them run `two-pairs-cascade`.
- **Charging one move per copy.** Ask: "How far does the fourth 4 go in a run of four?" Let them run `pile-of-four`.
- **Lowering a value.** Ask: "Is a move allowed to make a value smaller?" Let them run `decreasing-run`.

## Prerequisites

- Sorting a list and reading it in order.
- Adding up costs one step at a time.

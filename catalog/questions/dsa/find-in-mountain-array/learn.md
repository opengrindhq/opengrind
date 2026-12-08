## Pattern

Search for a turning point first, then search each sorted side of it.

## Key insight

One probe shows whether the array is still rising or already falling, so the highest value can be found by halving. After that, each side is sorted, and a normal sorted search finds the target on it. The rising side holds the smaller indices, so it is searched first.

## Questions that lead there

1. You can only ask for a value by index. If you read every index, how many calls does that take against a limit of one hundred?
2. Take an index in the middle and compare it with the next one. What does a rise tell you about where the highest value is? What does a fall tell you?
3. Once you know where the highest value is, what does each side look like?
4. Can the target sit on both sides? If it does, which index is the smallest?
5. So which side should you search first?
6. How many calls does one search of a sorted side take?

## Traps

- **Scanning from the left.** Ask how many calls that takes on a long array. Let them run `large-target-on-fall`.
- **Searching the falling side first.** Ask which index is the smallest when a value sits on both sides. Let them run `both-slopes-middle`.
- **Stopping at the highest value.** Ask what happens when the target is not the highest value. Let them run `only-on-falling-side`.
- **Stopping one short.** Ask whether the last index is ever checked by a search that stops while the window still has one index. Let them run `limit-low-on-fall`.

## Prerequisites

- Binary search on a sorted array, including what to do when the middle value is too large or too small.
- Reading a limit as a cost: how many calls a method makes, not only how long it runs.

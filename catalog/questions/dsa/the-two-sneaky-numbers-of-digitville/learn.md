## Pattern

One pass with a hash set of the values already passed.

## Key insight

When you reach the second copy of a number, the first has already gone by. Keep every value you pass in a set, and a value already in it is a repeat.

## Questions that lead there

1. Show `question`. Which two values came twice? How did your eye find them?
2. What if we only compare each value with the one before it? Show `unsorted-neighbours`, then step through it.
3. Why did that find nothing, when both values repeat?
4. What could we do to the list so that equal values always stand side by side?
5. Show `sorted-neighbours`, then step through it. When two neighbours differ, why can't the smaller one have a copy further right?
6. What does sorting cost, and did we need the whole list in order?
7. Say you are standing on the second 4. What one fact about the values behind you would settle it?
8. What could hold that fact for every value passed, and answer fast?
9. Show `seen-set`, then step through it. At each value, what do we ask, and what do we do with each answer?
10. Why must we ask before we add?

## Traps

- **Comparing neighbours without sorting.** Ask: "Do the two copies always touch?" Let them run `pair-alternating`.
- **Stopping one pair early after sorting.** Ask which neighbours the last pass compares. Let them run `example-2`, where the two 4s are the last pair.
- **Adding before asking.** Ask what the set holds when the value asks about itself. Let them run `example-1`.
- **Returning at the first repeat.** Ask how many numbers the answer should hold. Let them run `pair-sorted`.

## Prerequisites

- Lists and a single loop over them.
- What a set is: it holds each value once and tells you quickly whether a value is in it.

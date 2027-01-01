## Pattern

Two pointers from opposite ends of a sorted list, taking turns. Each step places one value and moves one end inward.

## Key insight

The values not placed yet are always a run of the sorted list, from `low` to `high`. So the largest one left is at `high` and the smallest is at `low`, and neither needs a search.

## Questions that lead there

1. Show `question`. Which value goes in the first place, and which goes in the second?
2. What is the simplest way to find each value? Show `search-each`, then step through it.
3. Look at the grid. How many looks did five values take? How many would 100,000 values take?
4. What do we know about `arr` that this search never used?
5. In a sorted list, where is the largest value? Where is the smallest?
6. Take the largest away. Where is the smallest of what is left? And the largest after that?
7. So what do we need to remember between steps? Show `read-ends`, then step through it.
8. In the grid, what do the crossed cells say about the work we saved?
9. What happens when `low` and `high` land on the same value?

## Traps

- **Dropping the middle value.** Taking values in pairs leaves one out when the length is odd. Ask how long the answer should be. Let them run `three-odd`.
- **Stopping when the two positions meet.** A loop on `low < high` leaves out the last value. Ask what should come back for a single value. Let them run `example-3`.
- **Moving the wrong end after a copy.** The same value is then copied again. Ask which value was just used up. Let them run `two-distinct`.
- **Starting with the smallest.** Ask which value the first place needs. Let them run `two-distinct`.

## Prerequisites

- Lists and indexes.
- A loop that runs until two positions cross.

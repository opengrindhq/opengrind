## Pattern

Counting how many intervals overlap at once: sort the starts and the ends separately, and sweep along both.

## Key insight

The rooms needed are the most meetings running at one moment. A start adds one and an end takes one away, and it makes no difference whose end it is. So the starts and the ends can be sorted apart and only counted.

## Questions that lead there

1. What is being asked? Show question. Which of these meetings can share a room?
2. You run the front desk, and the meetings come in start order. How do you pick a room for the next one? Show rooms, then step through it.
3. Stop where a room is opened although others are open already. What is true of every other room at that hour? Could a cleverer plan have managed with fewer?
4. So what does the answer measure, if you forget about the rooms?
5. How much work is it to look down every room, when thousands of meetings overlap?
6. When a meeting ends, does it matter which one it was? Show starts-and-ends, then step through it.
7. At one moment, how do you get the rooms in use from the dots alone?
8. Which dot should be taken next, and what does each kind do to the count? Show sweep, then step through it. Why can it stop before the last ends?
9. What if a start and an end fall at the same time? Find that step in sweep. Then show tie, and let them say what went wrong.

## Traps

- **Counting a start before an end at the same time.** Ask: "Is the first meeting still in the room at that moment?" Let them run `ties-trap`.
- **Trying only the last room used.** Another room may be free while that one is still busy. Let them run `last-room-trap`.
- **Forgetting to sort.** The meetings come in any order. Let them run `shuffled-nested`.

## Prerequisites

- Sorting a list of numbers.
- Walking two sorted lists together with two indices.

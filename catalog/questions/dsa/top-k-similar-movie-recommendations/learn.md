## Pattern

One lookup by position, then a slice from the front of a list. The slice ends at `k` or at the end of the list, whichever comes first.

## Key insight

The lists are already in the order to show, and the clicked movie's number is the position of its list. So nothing is searched or sorted. The only decision is where to stop: after the smaller of `k` and the list's length.

## Questions that lead there

1. Show `question`. What does one row of the table tell you?
2. The user clicked movie 0. Which row matters, and do you have to read the others to find it?
3. Is there anything to sort or score, or is the order already given?
4. Show `more-than-k`, then step through it. Why is one movie crossed out?
5. Now `k` is 5, but the list has two movies. What should come back? Show `fewer-than-k`, then step through it.
6. In each picture, what ran out first, the movies or the places?
7. Can you say both cases as one rule, with one `min`?
8. What does that rule give when the list is empty? And when `k` is 0?
9. What happens if the code reads `k` positions and never checks the list? Show `past-the-end`, then step through it.

## Traps

- **Reading k positions without checking the list's length.** Ask: "What is at position 1 of a list with one movie?" Let them run `short-list`.
- **Sorting the list first.** Ask who decided the order of the list. Let them run `example-1`.
- **Removing repeats.** Ask what the statement says about a movie that is listed twice. Let them run `duplicate-ids`.
- **Copying one movie before checking k.** Ask how many movies fit when there are no places at all. Let them run `base-1-k0`.

## Prerequisites

- Reading an item of a list by its position, counting from 0.
- A list whose items are lists.
- Taking a slice of a list, or copying part of it with a loop.

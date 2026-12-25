## Pattern

Two pointers moving the same way: one walks the even slots, the other walks the odd slots, and neither goes back.

## Key insight

An odd slot the search has passed holds an odd number, so it is finished. The next search can go on from where the last one stopped.

## Questions that lead there

1. Show `question`. Which numbers in the list are already in a place that suits them?
2. Look only at the even slots. When is one of them wrong?
3. An even slot holds an odd number. What kind of number does it need, and in which slots could that number be stuck?
4. What happens to both slots when you swap those two numbers?
5. Is there always an even number to find? Count the even slots and the even numbers.
6. Show `search-again`, then step through it. Which cells of the grid are looked at more than once?
7. Slot one was passed in the first search. What does it hold? Can that change later?
8. So where should the next search start?
9. Show `keep-place`, then step through it. What do the crossed cells stand for?
10. We never check the odd slots at the end. Why are they right?

## Traps

- **Swapping without looking.** Ask: "What is in the odd slot before you swap?" Let them run `odd-swap-trap`.
- **Trying only the slot next door.** Ask: "The next slot holds an odd number too. Where else can you look?" Let them run `equal-values-split`.
- **Putting all the evens first.** Ask: "Which indices do the evens need?" Let them run `evens-first-trap`.
- **Sorting by size.** Ask: "Does the size of a number tell you where it goes?" Let them run `falling`.

## Prerequisites

- Reading and swapping items of a list by index.
- The remainder operator, for telling even from odd.

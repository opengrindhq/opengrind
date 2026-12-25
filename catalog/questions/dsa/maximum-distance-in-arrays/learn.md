## Pattern

One pass over the lists, keeping a running minimum and maximum of the lists already passed.

## Key insight

A new list's largest value goes farthest against the lowest earlier value, and its smallest value against the highest earlier value. So two numbers stand in for every earlier list.

## Questions that lead there

1. Show `question`. Which two dots are farthest apart, if they must come from different lists?
2. Take just two lists. Can a value in the middle of a list ever beat both of its ends?
3. So how many sums does one pair of lists need, and which?
4. How would you find the answer with no cleverness at all? Show `every-pair`, then step through it.
5. How many pairs is that for 100,000 lists?
6. Show `two-numbers` up to the lists. One new list has arrived. Which earlier value is its largest value farthest from? Show the first gap.
7. Which earlier value is its smallest value farthest from? Show the second gap.
8. So what do you need to remember about the earlier lists, and what can you forget? Now show the two numbers kept.
9. Once the new list is measured, what changes for the next one? Show `walk`, then step through it.
10. Why does every pair of lists get covered, though we never go back?

## Traps

- **Overall extremes.** Taking the largest value of all minus the smallest of all. Ask which lists those two values came from. Let them run `same-list-trap`.
- **One direction only.** Working out only the new list's largest value minus the low. Ask what its smallest value could pair with. Let them run `one-way-trap`.
- **Updating too early.** Moving the low and high before measuring. Ask which list the low could now come from. Let them run `self-pair-trap`.
- **Starting the loop at the first list.** The low and high already come from it, so it is measured against itself. Let them run `same-list-trap`.

## Prerequisites

- Reading the first and last value of a list.
- Keeping the smallest and largest value seen while going through a list once.

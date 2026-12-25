## Pattern

Binary search on the answer: guess a cap on one painter's total, check it with one greedy walk, and rule out every cap on one side of it.

## Key insight

If a cap works, every bigger one works too, because the same sharing still fits. So the caps split once, into too small and big enough, and one check in the middle settles a whole side. The time per unit only multiplies the result at the end.

## Questions that lead there

1. Show `question`. Which painter decides when the job is finished?
2. Say no painter may paint more than 6 units. How would you hand out these boards, and how many painters would it take?
3. Show `hand-out`, then step through it. When does a board start a new painter?
4. Why does stopping a painter early, when the next board still fits, never help?
5. What is the smallest cap worth trying? Which cap surely works?
6. How would you find the answer from there, with no cleverness? Show `each-cap`, then step through it.
7. How many caps could that be with 100,000 boards of a million units each?
8. In that picture a cap of 11 works. What do you know about 12, without handing out anything?
9. A cap of 9 needs too many painters. What does that say about 8?
10. So which cap would you check first? Show `halve-caps`, then step through it.
11. When `mid` works, why does `hi` move onto `mid` and not below it?
12. Where does the time per unit come in, and when do you take the modulus?

## Traps

- **Giving each painter the same number of boards.** Ask: "If one board is very long, is that still fair?" Let them run `uneven-boards-trap`.
- **Forgetting the time per unit.** Ask: "Is the cap a length or a time?" Let them run `unit-time-trap`.
- **Starting the search at the average share.** Ask: "Can one board be longer than the average share?" Let them run `one-big-board`.
- **Dropping the middle cap when it works.** Ask: "Could that cap itself be the smallest?" Let them run `example-1`.
- **Multiplying in 32 bits.** Ask: "How large can the cap times the time per unit get?" Let them run `big-product`.

## Prerequisites

- A running sum over an array.
- Binary search on a sorted list.

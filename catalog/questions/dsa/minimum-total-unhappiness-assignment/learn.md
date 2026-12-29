## Pattern

Sort one list and match it to numbered slots in order, a greedy choice backed by an exchange argument.

## Key insight

When a higher guest sits just before a lower one, trading their slots never raises the total. Keep trading and the guests end in sorted order, so sorting them first gives the best total at once.

## Questions that lead there

1. Show `question`. What does one guest's unhappiness measure, and what makes the guests get in each other's way?
2. What if each guest in turn takes the nearest free slot? Show `nearest`, then step through it.
3. The guest with value 1 ended up at slot 3. Whose choice caused that, and could that guest have known?
4. Now start from any assignment. Show `trades` at its first step. What do the orange cells count?
5. Slot 2 has a 5 and slot 3 has a 2. What happens to each gap if they trade? Step once and check.
6. Step on to the trade that changes nothing. Who gained, and who lost?
7. Could both guests lose in such a trade? What would have to be true of their values?
8. Step to the end. What do you notice about the order of the guests?
9. So what could you do instead of making the trades? Show `in-order`, then step through it.
10. Why can't some other assignment beat this total?

## Traps

- **Nearest free slot, guest by guest,** the lower one on a tie. Ask: "Does the first guest know who else wants that slot?" Let them run `greedy-trap`.
- **Keeping the order given.** Ask: "Why should the first guest in the list get slot 1?" Let them run `reverse-pairs`.
- **Counting slots from 0.** Ask: "What number is the first slot, and what is the first position in your list?" Let them run `increasing`.
- **Dropping repeated values,** for example with a set. Ask: "Two guests share a value. How many slots do they need?" Let them run `two-guests-same`.

## Prerequisites

- Sorting a list of numbers.
- The gap between two numbers as an absolute difference.

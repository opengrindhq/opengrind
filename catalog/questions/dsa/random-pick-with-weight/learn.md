## Pattern

Give each index as many numbers as its weight, draw one number at random, and find its owner with prefix sums and a binary search.

## Key insight

Lay the weights end to end over the numbers from 1 to the total. Every number is equally likely, so each index gets exactly its share. The ends of the stretches only grow, so the owner of a number can be found by halving.

## Questions that lead there

1. Show `question`. If all four weights were equal, how would you pick? Why does that fail here?
2. You can draw any whole number in a range, all equally likely. Show `stretches` up to the numbers. How could you use them to favour index 0?
3. Now show who owns each number. How often does a random number belong to index 0?
4. A pick draws 7. How do you find its owner with only the weights? Show `scan`, then step through it.
5. What does that cost for 10,000 weights and 10,000 picks? Which work is the same on every pick?
6. What is the least you could store about each stretch to find an owner later? Show `build`, then step through it.
7. The ends only grow. You look at a middle end and it is before `r`. What can you rule out? What if it is past `r`?
8. Show `search`, then step through it. On the last pick `r` equals an end. Who owns it?
9. The search needs growing ends. Do the weights have to be sorted for that? Show `sorted-first`.

## Traps

- **Ignoring the weights.** Ask: "If index 1 weighs nine times index 0, how often should it come back?" Let them run `wide-pair`.
- **Sorting the weights.** Ask which index a place in the sorted list stands for. Let them run `sorted-trap`.
- **Scanning on every pick.** Ask how long the scan takes when the heavy weight comes last. Let them run `max-skew`.
- **Losing the boundary.** Ask who owns a number that equals an end. In `example-3`, a search for a strictly larger end sends 5 to index 2 and finds nothing for 10.

## Prerequisites

- Drawing a random whole number in a range.
- A running total over a list.
- Binary search for the first position that meets a condition.

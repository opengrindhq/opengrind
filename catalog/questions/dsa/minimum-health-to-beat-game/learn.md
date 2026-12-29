## Pattern

A greedy choice found in one pass: spend a single-use item where it saves the most, while adding up a total.

## Key insight

Every choice of level gives the same total minus what the armor saves there. On one hit it saves the smaller of the armor and the hit, so no level beats the biggest hit.

## Questions that lead there

1. Show `question`. Forget the armor. How much health do these four levels take in all?
2. Is a start of exactly that much enough? Show `one-left`, then step through it.
3. Why is it enough to look at health after the last level only?
4. Now use the armor, 4, on level 0, which hits for 2. How much does it save?
5. How would you find the best level with no cleverness at all? Show `each-level`, then step through it.
6. How many additions is that for 100,000 levels?
7. Look at the starts in the table. What is the only thing that differs from row to row?
8. Can a bigger hit ever let the armor save less? So which level is always a best choice?
9. Which two numbers do you need from the list? Show `one-pass`, then step through it.
10. What if the armor is bigger than every hit? Show `spare-armor`, then step through it.

## Traps

- **Taking off the whole armor.** Ask: "The hit is 3 and the armor is 5. How much damage was there to stop?" Let them run `armor-beyond-hit-trap`.
- **Forgetting the 1.** Ask what health is left after the last level. Let them run `example-1`.
- **Returning 0 when nothing hurts.** Ask whether a start of 0 is above zero. Let them run `all-zero`.
- **Using the armor on the first level.** Ask how much it saves there, and how much it could save elsewhere. Let them run `big-hit-inside`.

## Prerequisites

- Keeping a running total and a largest value in a single pass.
- Saying why a greedy choice is safe, at least informally.

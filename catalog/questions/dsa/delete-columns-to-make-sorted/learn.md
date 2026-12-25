## Pattern

Go through a grid one column at a time, and count the columns that break a simple rule.

## Key insight

A letter drops when it comes before the letter above it. A column is in order exactly when no letter drops. So one drop is enough to delete a column, and the letters below it never need reading.

## Questions that lead there

1. Show `question`. The words are the rows. Can one word on its own tell you whether a column stays?
2. Can deleting one column change the answer for another?
3. How could you test one column if you were allowed to sort it? Show `sorted-copies`, then step through it. What do the orange letters tell you?
4. Did you need the sorted column itself, or only a yes or no?
5. Read a column aloud from the top. At which letter do you know that it must go?
6. Can any letter below that one put the column right? Show `first-drop`, then step through it. Which letters are never read, and why is that safe?
7. If no letter drops, why must every letter be in order with the top one too?
8. What does the walk do when there is only one word?

## Traps

- **Comparing only the top and bottom letters.** Ask: "Can a column drop in the middle and still end on a later letter?" Step through the picture "Reading only the top and bottom letters", then let them run `dip-in-middle`.
- **Treating an equal letter as a drop.** Ask: "Is a column of repeated letters in order?" Step through the picture "Counting equal letters as a drop", then let them run `repeated`.
- **Counting a column once for each drop.** Ask: "What happens to your count when one column drops twice?" Let them run `falling-four`.

## Prerequisites

- Comparing letters by their place in the alphabet.
- Two loops, one inside the other, over a grid.

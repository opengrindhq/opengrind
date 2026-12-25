## Pattern

Bucketing: collect people by the size they ask for, and close each bucket as soon as it is full.

## Key insight

People who ask for the same size can swap places, so it only matters how many of them are together. One pile for each size is enough. A pile that reaches its size is a finished group, and a new pile starts empty.

## Questions that lead there

1. Show `question`. Take person 0. Who could be in a group with them, and who never could?
2. How would you build that one group by hand? Show `scan-ahead`, then step through it.
3. Look at the crosses. Why does the same person get passed over by more than one scan?
4. Persons 0, 4, 5 and 7 all ask for 2. Does it matter which two are together?
5. So when a new person arrives, what do you need to know about the people before them?
6. How do you know the moment a group is complete? Show `fill-piles`, then step through it.
7. Stop at person 4. What must happen to the pile for 2 before person 5 arrives?
8. Can anyone still be waiting at the end? What does the promise of a valid split tell you?

## Traps

- **Putting everyone of one size in one group.** Ask how many groups six people asking for threes make. Let them run `six-threes`.
- **Keeping only one group open.** Ask what happens to a person still waiting when a different size arrives. Let them run `interleaved-pair`.
- **Using the same list again after recording it.** Ask whether the recorded group is still the same list. Let them run `six-twos`.

## Prerequisites

- Lists, and a hash map from a value to a list.
- Knowing that storing a list in two places does not copy it.

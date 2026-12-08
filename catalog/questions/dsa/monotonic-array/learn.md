## Pattern

One pass over neighbouring pairs that remembers what has already happened.

## Key insight

A list can't be steady if it has both a climb and a drop. A level step changes neither, so the only question is whether both kinds of move appear.

## Questions that lead there

1. What is the answer for a list of one value? Why?
2. Compare a list that only climbs with one that only falls. Which steps would you have to allow in each?
3. Can a list that climbs and then drops ever be steady? Where does it stop being steady?
4. What do you need to remember about the steps you have already seen?
5. Once a fact is true, can a later step make it false again?

## Traps

- **Equal neighbours counted as a break.** Ask whether a list that holds a value for a while is still steady. Let them run `flat-steps-trap`.
- **Checking only one direction.** Ask what the check returns for a list that only falls. Let them run `falling-trap`.

## Prerequisites

- Looping over a list and comparing neighbours.
- Using a boolean flag.

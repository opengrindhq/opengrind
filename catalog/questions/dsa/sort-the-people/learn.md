## Pattern

Sorting by a key: one list is put in the order another list decides, so the two are tied together first.

## Key insight

Tie each name to its own height before anything moves. The sort then moves both as one unit, so a shared name can't mix two people up.

## Questions that lead there

1. Show `question`. Which list decides the order, and which list do you return?
2. How would you do it by hand, with no sorting at all? Show `rounds`, then step through it.
3. Read down the shortest person's column. How often was that height looked at? How many looks is that for 1000 people?
4. A sort avoids those rounds. If you sort the heights alone, how do you know which name goes with which height?
5. Could you look each height up by name? Show `name-clash`, then step through it. What happened to the first Sam?
6. If a name can't tell two people apart, what can?
7. So what should the sort move? Show `whole-pairs`, then step through it, following the two people called Dev.
8. Once everyone is in order, what do you return, and what do you leave behind?

## Traps

- **Sorting one list alone.** Ask: "The heights are in order now. Which name goes with the first one?" Let them run `shuffled-small`.
- **Looking heights up by name.** Ask what happens to the first person when a second person has the same name. Let them run `repeated-names-swap`.
- **Shortest first.** Ask which end a sort starts from when you give it no direction. Let them run `two-people-ascending`.

## Prerequisites

- Sorting a list by a chosen value, in either direction.
- Keeping two related values together as a pair or a small record.

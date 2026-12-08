## Pattern

Pairing every item of a list with every other item of the same list, once in each order.

## Key insight

Each crew meets every other crew twice, once at home and once away. Two rows are the same crew only when their ids match, so an id test removes self-pairs and keeps both orders of every other pair.

## Questions that lead there

1. In the three-crew example, how many fixtures does Oars play, and against which crews?
2. Is Blades at home against Oars the same fixture as Oars at home against Blades? Why or why not?
3. Should Oars ever appear as its own opponent? What would that row look like?
4. If there were only two crews, how many fixtures should there be? Write them out.
5. Suppose every crew is put next to every crew. How many combinations is that for three crews, and for six?
6. Looking at one combination, which values would tell you the two rows belong to the same crew?
7. Once the same-crew combinations are gone, what order must the rows come in, and which column sorts first?

## Traps

- **Keeping one order only.** They keep each pair once, so half the fixtures disappear. Ask: "With only Pike and Rook, does Rook at home against Pike count as a different fixture from Pike at home against Rook?" Run `two-crews`.
- **Comparing names.** They decide two crews are the same when their names match. Ask: "Two crews are both called Tide. Are they the same crew, and what tells you?" Run `duplicate-names`.
- **Crews against themselves.** They forget the id test and pair a crew with itself. Ask: "With only one crew on the list, how many fixtures should come back?" Run `one-crew`.
- **Ordering by name.** They sort the rows by the crew names. Ask: "In this league, which crew has the smallest id, and does it come first when you sort by name?" Run `id-order`.

## Prerequisites

- Joining a table to itself under two different aliases.
- Comparing two id columns in an ON or WHERE condition.
- Ordering a result by more than one column.
- Checking a small result by hand before trusting a query.

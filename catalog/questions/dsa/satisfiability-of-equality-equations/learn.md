## Pattern

Group items that must be treated the same, then check the rules that say two items must differ.

## Key insight

Equality is transitive: if a equals b and b equals c, then a equals c, even if no equation says so. Joining items into groups as you read the equalities captures every such chain. A != rule only breaks when both of its letters end up in one group.

## Questions that lead there

1. If a equals b and b equals c, what can you say about a and c?
2. Which equations can you use before you know the whole set?
3. How would you record which letters have been joined together?
4. Once the groups are built, what does a != equation tell you about its two letters?
5. Does the order of the equations change the answer?

## Traps

- **Checking != as you read.** Ask: "What if the == that joins these letters comes later?" Let them run `order-trap`.
- **Looking only at equations written directly.** Ask: "Does a equal c in any single equation?" Let them run `transitive-trap`.
- **Forgetting that a letter can never differ from itself.** Ask: "Can a != a ever be true?" Let them run `single-self-unequal`.

## Prerequisites

- Arrays indexed by number, and mapping letters to numbers with their character codes.
- Following a chain of links until it ends.

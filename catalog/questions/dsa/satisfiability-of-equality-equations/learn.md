## Pattern

Some rules say two things must match, and others say two things must differ. Group everything that must match, then check the rest against the groups. The groups are kept with union-find.

## Key insight

Equality passes along a chain: if a equals b and b equals c, then a equals c. So all the == equations together split the letters into groups. A != breaks only when both its letters are in one group, and that is known only after the last == is read.

## Questions that lead there

1. Show `question`. Can you find numbers that make all three equations hold? Which letters had no choice?
2. If a equals b and b equals c, what can you say about a and c?
3. How could you mark which letters are tied so far? Show `relabel`, then step through it.
4. In `relabel`, why did d get a new label when b==c was read?
5. How many labels might one == rewrite? What if there were a million names, not 26 letters?
6. How could a whole group move by changing one thing? What would each letter need to remember?
7. Show `join`, then step through it up to c==a. When b==c is read, which arrow is new, and which letters does it move?
8. What did c==a change about the groups, and why?
9. Now what does a != ask of the groups? Step through the last two steps of `join`.
10. If every != has its letters in two groups, how do you pick the numbers?
11. Could we check each != as we read it? Show `too-early`, then step through it.

## Traps

- **Checking != as you read.** Ask: "What if the == that ties these letters comes later?" Let them run `order-trap`.
- **Looking only at pairs written in one equation.** Ask: "Does any single equation say a equals c?" Let them run `transitive-trap`.
- **Comparing parents, not roots.** Two letters can have different parents and still lead to one root. Let them run `cycle-break`.
- **Relabelling only the letters named in the equation.** Ask what happens to the letters tied to them earlier. On a==b, then c==b, letter b swaps between two labels and the passes never settle.
- **Skipping an equation that names one letter twice.** Ask: "Can a letter differ from itself?" Let them run `single-self-unequal`.

## Prerequisites

- Arrays indexed by number, and turning a letter into a number from 0 to 25.
- Following a chain of links until it ends.

## Pattern

Filling a line from "this one comes before that one" rules, and asking at every place whether there was a choice. It is a topological sort that also checks the order is the only one.

## Key insight

Only a free person, one with nobody taller still outside the line, can stand next. If exactly one person is free at every place and everyone gets placed, the order is forced. Two free people at once mean a choice, and nobody free with people left means a loop.

## Questions that lead there

1. Show `question`. What does one relation tell you about where two people stand?
2. How could you answer by trying every order? How many orders is that for ten people?
3. Who could stand at the very front? What must be true of that person?
4. Once the front person is placed, who could stand next? What would you keep for each person to know that quickly?
5. Show `take` at its start. What does each count mean, and who is free?
6. After each step, which counts change? Step through `take`.
7. Why is each of those places forced?
8. What if two people are free for the same place? Show `fork`, then step through it.
9. What if nobody is free but people are left? Show `circle`, then step through it.
10. How many times is each relation looked at in all?

## Traps

- **Checking only that everyone gets placed.** They place people the same way but never look at how many were free. Ask: "Could someone else have stood there?" Let them run `fork-trap`.
- **Checking only the start.** They make sure one person is free at the start, then stop looking. Ask: "After the first two are placed, who could be third?" Let them run `middle-fork`.
- **Forgetting the people left over.** They return true once nobody is free, without comparing the number placed with n. Ask: "If nobody is free, is everyone in the line?" Let them run `example-3`.
- **Raising a count twice and lowering it once.** They count every repeated relation but store each shorter person only once. Ask: "What does the same relation given twice do to the count?" Let them run `repeated-pairs`.
- **Missing a person no relation names.** They take the people from the relations and not from n. Ask: "Where does a person nobody mentioned stand?" Let them run `unrelated-person`.

## Prerequisites

- A directed graph stored as a list for each person.
- A list used to hold people waiting their turn.
- Counting operations in O notation.

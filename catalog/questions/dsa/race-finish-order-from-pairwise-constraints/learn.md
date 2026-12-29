## Pattern

Filling places from "this one comes before that one" pairs, and asking at every place whether there was a choice. It is a topological sort that also reports a loop and whether the order is the only one.

## Key insight

Only a free racer, one with nobody unplaced who must finish ahead, can take the next place. One free racer at every place means the order is forced. Two at once means a choice. Nobody free with racers left means a loop, and a loop outranks a choice.

## Questions that lead there

1. Show `question`. What does one pair tell you about two places? What about the racer in no pair?
2. How could you answer by trying every order? How many orders is that for ten racers?
3. Who could finish first? What must be true of that racer?
4. Once first place is filled, who could be next? What would you keep for each racer to know that quickly?
5. Show `forced-line` at its start. What does each count mean, and who is free?
6. Step through `forced-line`. Why was each of those places forced?
7. What if two racers are free for the same place? Show `two-free`, then step through it.
8. Can you return 2 the moment you see a choice? Show `stuck-loop` and step to the choice. What could still go wrong further down?
9. Take the last step of `stuck-loop`. Why will the racers left never be free?
10. At the end you know how many were placed and whether there was a choice. Which do you check first?

## Traps

- **Checking only the start.** They make sure one racer is free at the start, then stop looking. Ask: "After the first racer is placed, who could be second?" Let them run `fork-trap`.
- **Answering at the first choice.** They return 2 as soon as two racers are free. Ask: "Do you know yet that any order fits?" Let them run `example-4`.
- **Forgetting the racers left over.** They return the first and last racer placed without comparing the number placed with n. Ask: "If nobody is free, is everyone placed?" Let them run `cycle-with-tail`.
- **Raising a count twice and lowering it once.** They count every repeated pair but store each racer behind only once. Ask: "What does the same pair given twice do to the count?" Let them run `repeated-pair`.
- **Missing a racer no pair names.** They take the racers from the pairs and not from n. Ask: "Where does a racer nobody mentioned finish?" Let them run `example-2`.

## Prerequisites

- A directed graph stored as a list for each racer.
- A list used to hold racers waiting their turn.
- Counting operations in O notation.

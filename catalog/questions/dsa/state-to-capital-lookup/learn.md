## Pattern

Two lists matched by position, turned into one table that maps each name to its value, so a question by name takes one lookup.

## Key insight

Each state appears once, so its name alone is enough to identify its capital. Read each pair once, store it under the state's name, and the name leads straight to the answer.

## Questions that lead there

1. Show `question`. How do you know which capital belongs to Maine?
2. We are asked about Iowa. What is the plainest way to find its capital?
3. How many names might that scan read in a list of 100,000 states?
4. Now someone asks about a second state. What does the scan still know from the first time?
5. What could we write down on one reading, so that later questions don't need the lists?
6. In that table, which side should we look up by: the state or the capital?
7. Show `fill-then-ask`, then step through it. What does each step add?
8. Why does a new entry never replace an old one?
9. At the last step, how do we know Iowa is in the table?
10. Show `last-skipped`, then step through it. Which name was never compared, and why?
11. For a single question, does the table save any time over the scan? When does it pay off?

## Traps

- **Stopping one position early.** Ask: "Which name does your loop read last?" Let them run `last-state`.
- **Mapping capitals to states.** Ask: "What happens to the table when two states have the same capital?" Let them run `same-capitals`.
- **Accepting a partial match.** Ask: "Is Region 1 the same state as Region 10?" Let them run `unsorted-numbers`.
- **Sorting one list alone.** Ask: "After you sort the states, does each capital still sit at its state's position?" Let them run `example-1`.

## Prerequisites

- A loop over a list by position, and where it stops.
- Comparing two strings for an exact match.
- A table that stores a value under a key, and what one lookup costs.

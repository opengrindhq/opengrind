## Pattern

Giving each different value a place in a ranking, where equal values share a place and no place is skipped.

## Key insight

A place counts the different totals above, not the entries above. So keep each total once, then number what is left from the highest down. A tie is then one row, and it uses up one place.

## Questions that lead there

1. Look at the entries (picture: entries). Two bakers share the highest total. How many rows should that total get in the result?
2. Sort the entries by points, highest first. How many different totals do you see, and so how many places should there be? (picture: by-entry)
3. Give every entry its own number, in that order. What happens to the total that two bakers share? (picture: by-entry)
4. Now let a tie share a number, as in a race. After two entries share first place, what does the next total get, and is that what we want? (picture: by-entry)
5. Suppose you keep those race places and drop the repeated rows. Does the gap close? Which runs first, the numbering or the DISTINCT? (picture: late-distinct)
6. So what could you do to the entries before you number them? (picture: one-each)
7. Number the totals that are left. For the lowest one, how many different totals are above it, and how does that count match its place? (picture: places)
8. If you had no function to number rows, how could you count your way to a place? (picture: counting)

## Traps

- **Numbering entries.** Each tied entry gets its own number, so one total has several rows and several places. Ask: "Three entries share a total. How many rows does your query give for it?" Let them run `several-ties`.
- **Skipping numbers after a tie.** RANK gives the tie one place and then jumps, and a DISTINCT in the same SELECT doesn't repair it. Ask: "After two entries tie for first, what place does the next total get?" Let them run `ties-at-top`.
- **Counting entries above.** In the counting version, COUNT(*) counts a tied total more than once, which brings the gap back. Ask: "How many different totals are above the lowest one, and how many entries?" Let them run `ties-at-bottom`.
- **Leaving out the final ORDER BY.** The one inside OVER only sets the numbers. A numbering query often comes out sorted anyway, so it can pass by luck; the counting version fails. Ask: "What in your query puts the highest total first?" Let them run the counting version on `out-of-order`.

## Prerequisites

- Sorting rows from highest to lowest.
- What SELECT DISTINCT drops.
- What a window function is, at least in outline.
- Naming a step of a query with WITH.

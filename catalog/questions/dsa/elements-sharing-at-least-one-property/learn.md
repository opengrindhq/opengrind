## Pattern

Counting with a hash map: one pass to count, a second pass to ask. Each property gets counts of its own.

## Key insight

An element needs to know only whether someone else holds its value, not who. Every element is in its own counts, so a count above 1 in a property means another element holds that value there.

## Questions that lead there

1. Show `question`. Which elements share a property here, and in which column?
2. Element 20 and element 30 both hold a 4. Do they match? Why not?
3. Element 10 holds 5 twice. Does it match anyone?
4. How would you find the answer with no cleverness at all? Show `every-pair`, then step through it.
5. About how many pairs is that for 100,000 elements?
6. Look at one property only. Do you need to know who holds the same value, or only whether someone does?
7. What could you write down in one pass to answer that? Show `counting`, then step through it.
8. At the last step, why does the 4 under first stay at 2?
9. Element 30 is counted too. So what does a count of 1 tell it, and what does a count of 2 tell it? Show `reporting`, then step through it.
10. Why can't we decide about element 30 during the first pass?
11. In what order did we find the ids, and what does the question ask for?

## Traps

- **One set of counts for all three properties.** Equal values in different properties then match. Let them run `cross-property-trap`.
- **Letting an element match itself.** With shared counts, a value repeated inside one element reaches 2 by itself. Let them run `no-match-with-repeat`.
- **Deciding during the first pass.** Checking only the values seen so far reports the later element of a match and misses the earlier one. Let them run `best-at-ends`.
- **Returning the ids in input order.** Let them run `decreasing-ids`.

## Prerequisites

- Hash maps: store a count under a key, then look it up.
- Going through a list of rows and reading a row's columns.

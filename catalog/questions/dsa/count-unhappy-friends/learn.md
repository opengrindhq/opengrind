## Pattern

Turn each ranked list into a table of places once, then answer every "who is liked more?" question with one lookup.

## Key insight

A list says who is at each place, but every check needs the place of a given person. Store that place for every pair of people. Then each person needs only one walk over their own list, up to their partner.

## Questions that lead there

1. Show `question`. Look at person 2's row. Who would person 2 rather be with than their partner?
2. Is that enough to make person 2 unhappy? What else must we know?
3. Show `two-wishes`, then step through it. Why does 3 refuse person 0, and why does 2 not?
4. With only the lists, how would you find out whether 2 likes person 0 more than its partner? How many cells might you read?
5. With 500 people, how many times would you do that search?
6. What could you store so that the search becomes one lookup? Show `fill-ranks`, then step through it.
7. Reading a list from the left, which names are worth asking? When can you stop?
8. Show `check-wishes`, then step through it. Before each step, say which two ranks will be compared, and in whose row.
9. Persons 0 and 2 both end up unhappy. Could exactly one person ever be unhappy?

## Traps

- **Checking only one side.** Ask: "Would that person leave their own partner?" Let them run `trap-zero`: counting every wish gives 1, and nobody is unhappy.
- **Reading the wrong row.** The comparison belongs to the other person's row, not to the row of the person being checked. Mixing them up counts wishes nobody returned. Let them run `trap-zero`: it gives 1 again, and the answer is 0.
- **Walking past the partner.** People after the partner are liked less, even if they would say yes. Let them run `example-4`: walking on gives 4, and the answer is 2.
- **Counting a person twice.** Two returned wishes still make one unhappy person. Let them run `four-crossed`: without the early stop, the count is 8, and there are only four people.

## Prerequisites

- Lists of lists, read by row and column.
- Nested loops, and leaving the inner one early.

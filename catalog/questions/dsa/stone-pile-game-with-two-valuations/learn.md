## Pattern

Greedy on a two-player game: give each stone one number that both players agree on, sort by it, and let them take turns.

## Key insight

A stone moves the lead up by Alice's value or down by Bob's, depending on who takes it. So who gets it matters by the two values added, the stone's swing. That number is the same for both players, so both want the largest swing left.

## Questions that lead there

1. Show `question`. Which stone would you take first, if you were Alice?
2. How would you find the best first take with no cleverness at all? Show `every-game`, then step through it. Which stone does Alice start with, and is it her most valuable one?
3. Why is the other player's lead subtracted in each box?
4. How many sets of stones would 100,000 stones have?
5. What if each player takes the stone worth most to themselves? Show `own-best`, then step through it. What did Alice leave behind?
6. Write the lead as Alice's points minus Bob's. Where does it go if Alice takes a stone, and where if Bob does? Show `swing`, then step through it.
7. So how much does it matter who gets the stone? Is the answer different for Bob?
8. Which stone should each player take, then? Show `walk`, then step through it.
9. Give Bob every stone to start with. What does the lead change by, each time one goes to Alice instead?

## Traps

- **Taking the stone worth most to you.** Ask what the other player can take next. Let them run `steal-the-five`: it returns -1, but Alice can win.
- **Subtracting the two values instead of adding them.** Ask how a stone worth a lot to both players would rank. Let them run `second-steal`: sorting by the difference returns 0, but Alice can win.
- **Comparing the sums of the two lists.** Ask whether a player gets every stone. Let them run `example-1`: both lists add up to 8, but Alice wins.
- **Returning the lead itself.** Ask what the three allowed answers are. Let them run `example-1`: the lead is 3, and the answer is 1.

## Prerequisites

- Sorting positions by a value worked out for each one.
- Best play for two players: a take is judged by what it leaves for the other.

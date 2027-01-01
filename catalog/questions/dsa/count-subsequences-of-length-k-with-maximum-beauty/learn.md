## Pattern

Count the best choices without listing them: settle what every best choice shares, then count the ways to fill the rest.

## Key insight

The k-th largest count is a cut-off. Letters above it are in every best choice, letters below it are in none, and only the letters tied at it can change. So the answer is one product: the positions of the letters above, the ways to take the tied letters, and the positions of the tied letters taken.

## Questions that lead there

1. Show `question`. If you pick the letters b, c and d, what is the beauty? Does it matter which b you take?
2. So how many choices have exactly the letters b, c and d?
3. How would you find the answer with no cleverness at all? Show `every-set`, then step through it. What must happen to the total when a larger beauty turns up?
4. Look at the sets that are not crossed out at the end. What do they share, and where do they differ?
5. How many sets of 13 letters do 26 letters have?
6. Show `cut-off` at its start. What is the largest beauty, straight from the ranked counts?
7. Could a best choice leave out b? Could it have a? Step through `cut-off`.
8. What is left to count once b is settled?
9. How many ways are there to take 2 of 3 letters? Show `choose-ties`. For the newest letter, what are the two cases?
10. Which three numbers multiply to give the answer?

## Traps

- **Taking the first k counts and stopping.** Ask: "Which other letter could take the last place?" Let them run `three-way-tie`.
- **Multiplying by the number of tied letters.** That is right only when one place is left. Let them run `four-singles`.
- **Multiplying by the cut-off once.** Every tied letter taken has its own positions. Let them run `pairs-tie`.
- **Counting sets of letters, not positions.** Let them run `one-letter-repeated`.
- **Too few different letters.** There is no k-th count to read. Let them run `example-3`.

## Prerequisites

- Counting how often each letter appears.
- Multiplying independent options, and adding separate cases.
- Taking a remainder after each product.

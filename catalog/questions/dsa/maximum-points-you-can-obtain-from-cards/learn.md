## Pattern

A sliding window of fixed size, over the cards left behind and not the ones taken.

## Key insight

However you split the `k` takes between the ends, the cards left behind are one block of `n - k` side by side. All the cards add up to the same total every time. So the best score is that total minus the cheapest block.

## Questions that lead there

1. Show `question`. Does the order in which you take the cards change the score?
2. So what is the one thing you choose? How many choices are there?
3. How would you find the best one with no cleverness at all? Show `every-split`, then step through it.
4. How much adding up is that when `k` is 50,000?
5. Look at the orange cards in every row. What do you notice about where they sit, and how many there are?
6. If you knew the points left behind, how would you get the score?
7. So which block do you want to leave?
8. The block moves one place right. Which cards change? Show `slide`, then step through it.
9. Now try the first idea most people have: always take the bigger end card. Show `greedy`, then step through it. Which card did it never see?
10. What happens to the block when `k` is the number of cards?

## Traps

- **Taking the bigger end first.** Ask what sits behind the smaller end card. Let them run `greedy-trap`.
- **Searching for the best run of k cards.** Ask whether the cards taken have to be side by side. Let them run `run-trap`.
- **Making the block k cards long.** The block holds the cards you leave, so it is n minus k long. Let them run `rising-small`, where the two lengths differ.
- **Worrying about an empty block.** With every card taken, the block's sum is 0. Let them run `whole-row-small`.

## Prerequisites

- Arrays and running totals.
- Updating a sum when one item enters and one leaves.

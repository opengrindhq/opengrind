## Pattern

A row of choices where each choice rules out its neighbour. Each step depends only on a few earlier answers.

## Key insight

Each shop is either taken or skipped. Taking it means the shop before it was not taken. So the best total up to a shop needs only two numbers from before it: the best when the previous shop was taken, and the best when it was not.

## Questions that lead there

1. Work out the answer for one shop, then two shops, then three. What is the new decision each time?
2. If you take shop i, which shops are ruled out? What does that leave you to choose from?
3. Could a simple greedy rule, such as taking the richest shop, always work? Try a row with a rich shop in the middle.
4. Which earlier answers do you need to know for shop i? Can you keep fewer of them?
5. After the last shop, which of your two totals is the answer?

## Traps

- **Taking the richest shop first.** Ask: "What happens to the two shops beside it?" Let them run `middle-richest`.
- **Fixed patterns.** Ask what the pattern does with both end shops of a row like `5, 1, 1, 5`. Let them run `ends-both-win`.
- **Updating the taken total before the skipped one.** Ask which total a skipped shop should read. Check the row `middle-richest` after the first update.

## Prerequisites

- Recurrences, where each answer is built from earlier answers.
- Keeping a few running values instead of a whole table, once you know which ones are read.

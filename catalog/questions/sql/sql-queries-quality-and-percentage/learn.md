## Pattern

Rates for each group: one output row a phrase, with an average and a percentage, both worked out from every row of that phrase in one pass.

## Key insight

Every row of a phrase counts in both numbers, so mark the poor ratings instead of filtering to them. The marks add up to the poor count, the rows give the total, and a phrase with no poor rating keeps its row with 0. Each division needs a decimal on one side, because a fraction lost in the division can't come back in the average or the rounding.

## Questions that lead there

1. Baguette has three ratings and bun has two. How many rows do we want back, and which phrase should show 0? (picture: meet)
2. Bun's second rating is 3 stars in slot 2. What is its score by hand, and what does the query give when both numbers are whole? (picture: divide)
3. Would taking the average afterwards bring the lost half back? (picture: divide)
4. Baguette's three scores are 4, 2.5 and 1. How do you turn them into one row? (picture: average)
5. What do you get for baguette if you average the stars and the slots first, and then divide? Is that what the question asks? (picture: average)
6. Suppose you keep only the ratings under 3. What is left of baguette, and what is left of bun? (picture: filter-first)
7. You join that count back to the full table. Which phrase is still missing, and why? (picture: filter-first)
8. How could you mark each row so that the marks add up to the number of poor ratings? What does a rating of exactly 3 get? (picture: poor)
9. Pretzel has two poor ratings in three. What is 200 divided by 3 in whole numbers, and can rounding repair it? (picture: percent)
10. Two focaccia rows match in everything but their id. Do they count once or twice? (picture: repeats)
11. Read the final rows aloud. Does every phrase appear once, and what was each number worked out from? (picture: result)

## Traps

- **Dividing whole numbers.** Stars over slot loses its fraction in each row, before the average is taken. Ask: "What is 3 divided by 2 when both are whole numbers?" Let them run `integer-division`.
- **Averaging first, then dividing.** The average stars over the average slot is not the average of the rows' scores. Ask: "What are baguette's three scores, and what is their average?" Let them run `no-poor-results`.
- **Counting the poor rows apart and joining the count back.** A phrase with no poor row has nothing to match and is lost. Ask: "What does an inner join do with a phrase that has no poor count?" Let them run `no-poor-results`.
- **Counting the good rows and taking the rest.** The same loss on the other side: a phrase with only poor ratings disappears. Ask: "What is the good count of a phrase with no good rating?" Let them run `only-poor-results`.
- **Whole numbers in the percentage.** The fraction is cut before the rounding sees it. Ask: "What is 200 divided by 3 when both are whole numbers?" Let them run `two-decimal-rounding`.
- **Merging repeated ratings.** Removing rows that look the same changes both numbers. Ask: "Are two rows with the same values one rating or two?" Let them run `duplicate-rows`.

## Prerequisites

- Grouping rows, and taking an average, a sum or a count for each group.
- Writing 1 or 0 in a row, depending on a condition.
- Dividing whole numbers and dividing decimals, and rounding the result.
- What an inner join does with a row that has no match.

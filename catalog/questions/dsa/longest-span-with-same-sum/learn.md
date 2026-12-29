## Pattern

A running total (prefix sum) of differences, with a hash map of first positions. A condition on two equal sums becomes a condition on two equal totals.

## Key insight

At each position take the gain, a1 minus a2. When the running total of the gains comes back to a value it had before, the gains in between cancel out, so both arrays have the same sum there. The first position of each total gives the longest span.

## Questions that lead there

1. Show `question`. Can you find a span where both arrays have the same sum?
2. How would you find the longest with no cleverness at all? Show `every-span`, then step through it.
3. How many spans is that for 100,000 positions? What does each row add up again?
4. To know if a span balances, do you need both sums, or only their difference?
5. Call a1 minus a2 at one position its gain. What do the gains of a balanced span add up to?
6. Draw the running total of the gains as a line. Show `heights`, and step until the line comes back to an old height. What is true of the positions in between?
7. What total do we have before the first position, and where do we write it down?
8. Step to position 3. The line has now had this height three times. Which earlier point gives the longest span?
9. So what does the table need to hold for each total, and when do you write to it? If they would overwrite it, show `latest-trap` and step through it.

## Traps

- **Only spans from the start.** Ask: "Could the best span start later?" Let them run `best-inside`.
- **Overwriting the stored position.** Ask: "Which earlier position with the same total gives the longest span?" Let them run `example-4`.
- **Forgetting the total before the arrays.** A span that starts at the front needs total 0 at position −1. Let them run `start-trap`.
- **Skipping positions where the values are equal.** Their gain is 0, but they still make the span longer. Let them run `all-zero`.

## Prerequisites

- Running totals, also called prefix sums, over a list.
- A hash map, for looking up a value in constant time on average.

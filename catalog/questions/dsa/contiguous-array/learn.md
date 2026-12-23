## Pattern

A running total (prefix sum) with a hash map of first positions. A condition on equal counts becomes a condition on two equal totals.

## Key insight

Count each 1 as +1 and each 0 as −1. When the running total comes back to a value it had before, the values in between cancel out, so they hold as many 1s as 0s. The first position of each total gives the longest stretch.

## Questions that lead there

1. Show `question`. Which stretches here hold as many 0s as 1s?
2. How would you find the longest with no cleverness at all? Show `every-stretch`, then step through it.
3. How many stretches is that for 100,000 values? What does each row count again?
4. To know if a stretch balances, do you need both counts, or only their difference?
5. Count each 1 as +1 and each 0 as −1. What does a balanced stretch add up to?
6. Draw the running total as a line. Show `heights`, and step until the line comes back to an old height. What is true of the values in between?
7. What total do we have before the first value, and at what position? Step to the stretch that starts at the front.
8. The line has now had the same height three times. Which earlier point gives the longest stretch? Show the last step.
9. So what does the table need to hold for each total, and when do you write to it? If they would overwrite it, show `latest-trap` and step through it.

## Traps

- **Only stretches from the start.** Ask: "Could the best stretch start later in the list?" Let them run `trap-start-only`.
- **Overwriting the stored position.** Ask: "Which earlier position with the same total gives the longest stretch?" Let them run `trap-latest-place`.
- **Forgetting the total before the list.** A stretch that starts at the front needs total 0 at position −1. Let them run `mixed-pair`.

## Prerequisites

- Running totals, also called prefix sums, over a list.
- A hash map, for looking up a value in constant time on average.

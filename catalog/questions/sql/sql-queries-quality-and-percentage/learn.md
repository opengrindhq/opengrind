## Pattern

Rates per group: one output row for each phrase, with an average and a share, both worked out from every row of that phrase.

## Key insight

Every row of a phrase counts, in the average and in the share. Each division needs one side as a decimal number, or the fraction disappears. Then a phrase with no poor rating still shows up, with a share of zero.

## Questions that lead there

1. Take the sourdough row in slot 3 with a rating of 2. What is its stars divided by its slot, by hand?
2. Do the same division with both numbers as whole numbers. What do you get, and what has gone missing?
3. Sourdough has four rows. How many of them are under 3, and what share is that of all four?
4. Rye has three ratings of exactly 3. Is a 3 poor? Which rows should the share count?
5. Suppose you count the poor rows first and join that count back. What happens to a phrase with no poor row at all?
6. Work out 200 divided by 3 with whole numbers, then with a decimal. Which one keeps the share you want before you round?

## Traps

- **Dividing whole numbers.** Stars divided by slot gives 1 for 3 over 2. Ask: "What is 3 divided by 2 when both are whole numbers?" Let them run `integer-division`.
- **Joining a count back.** They count the poor rows in a side step and join it on. Ask: "What does a join do to a phrase with nothing to match?" Let them run `no-poor-results`.
- **Starting from the good rows.** They count the ratings of 3 or more, join that back, and take the rest. Ask: "What is the good count for a phrase with no good rows?" Let them run `only-poor-results`.
- **Whole numbers in the percentage.** They multiply by 100 and divide whole numbers. Ask: "What is 200 divided by 3?" Let them run `two-decimal-rounding`.
- **Counting a repeat once.** They drop repeated phrase, slot and rating rows. Ask: "Are two identical rows one rating or two?" Let them run `duplicate-rows`.

## Prerequisites

- Reading a small table by hand.
- Grouping rows and taking an average or a count for each group.
- Filtering rows with a comparison to a number.
- Why whole-number division drops the fraction.

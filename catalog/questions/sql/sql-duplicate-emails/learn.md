## Pattern

Finding values that repeat across rows, where the same value can be spelled in different ways and some values are missing.

## Key insight

Two addresses count as one when they match once letter case is ignored. A missing address matches nothing, not even another missing one. So group the addresses after ignoring case, drop the missing ones, and keep each group with more than one row.

## Questions that lead there

1. In the example, which addresses appear on more than one row? Count them by hand.
2. Are there rows that look like duplicates but differ only in letter case? What would you do with them?
3. Look at the two rows with no address. Do they match each other? Should they be listed?
4. If an address sits on three rows, how many times should it appear in your result?
5. How would you count the rows for each address, all at once?
6. Which of those groups should be kept, and which should be dropped?
7. Once you have the groups, how do you turn each kept group into a single line of output?

## Traps

- **Matching the raw spelling.** They treat two spellings that differ only in capitals as two addresses. Ask: "Are those two spellings the same address for this table?" Run `case-variants`.
- **Listing missing addresses.** Two missing addresses look equal to them. Ask: "Does a missing address equal another missing address?" Run `two-nulls`.
- **Listing an address once per pair.** They join the table to itself and list every match. Ask: "How many matching pairs does an address with three rows make?" Run `triple-copy`.
- **Trusting the example alone.** The example has no case variant and no triple copy. Ask: "Which kinds of row does the example leave untested?" Run `mixed-run`.

## Prerequisites

- Grouping rows and counting each group.
- Comparing text while ignoring letter case.
- How NULL behaves in a comparison.
- Keeping only the groups that pass a condition on their count.

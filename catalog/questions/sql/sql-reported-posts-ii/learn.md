## Pattern

Averaging a share over groups, where each group first needs its own distinct count before a yes-or-no check.

## Key insight

Work in two steps. First, cut the flags down to one row per spam note per day. Then compute each day's share from those rows, and only then average the shares. Each day counts once, however often a note was flagged or removed.

## Questions that lead there

1. In the example, which notes were flagged as spam on 2 February, and how many flag rows are there for them?
2. How many times should note 10 count for 2 February? What does its second flag change?
3. Note 13 was flagged on 3 February and its only takedown is dated 1 February. Should that takedown count for the flag? Why or why not?
4. Which days should take part in the average? Is 4 February a day with a flag at all?
5. What is the share for each day, before any averaging? Write the three shares down.
6. Would the answer change if 2 February had five flags instead of three, all for notes already counted?
7. Once you have one share per day, how do you combine them so that every day counts equally?

## Traps

- **Counting every flag row.** The same note is counted each time it was flagged. Ask: "How many times does note 10 count on 2 February?" Let them run `double-report`.
- **Trusting any takedown.** A removal of a different note is matched to the flagged one. Ask: "Whose takedown is this, and was that note flagged?" Let them run `never-removed`.
- **Letting quiet days in.** A day with only abuse flags joins in as 0. Ask: "Should a day with no spam at all take part?" Let them run `no-spam-day`.
- **Counting a removal from before the flag.** Ask: "Did the takedown come before the flag or after it?" Let them run `removed-before-report`.
- **Counting a note removed twice twice.** Ask: "If a note has two takedowns, how many times does it count on its day?" Let them run `mixed-days`.

## Prerequisites

- Filtering rows with WHERE and a comparison.
- Grouping rows and counting them per group.
- Comparing two dates stored as text.
- Averaging a column, and rounding the result.

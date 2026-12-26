## Pattern

Parse, filter, then sort: turn each piece of text into a small record, drop the ones you don't want, and order the rest once.

## Key insight

Once every entry is a tag and a number, one sort from the highest weight down gives the answer. It must leave entries with equal weights in header order.

## Questions that lead there

1. Show `question`. Where does one entry end and the next begin?
2. What are the parts of one entry, and which part can be missing? Show `read-entries`, then step through it.
3. What weight does an entry have when none is written?
4. What does a weight of 0 mean, and when is the best time to drop that entry?
5. How would you find the tag that goes first? And the next one? How many looks is that for 4,000 entries?
6. All the weights are known before you start ordering. What can do the ordering in one go? Show `one-sort`, then step through it.
7. Two entries have weight 0.5. Which goes first, and what must the sort promise?
8. Could you sort from the lowest weight up and then reverse? Show `reverse`, then step through it.

## Traps

- **Reversing a sort that runs from lowest to highest.** Ask: "What happens to two equal weights when the row is reversed?" Let them run `all-equal-weights`.
- **Treating a missing weight as 0.** Ask: "What does the statement say about an entry with no weight?" Let them run `default-beats-zero`.
- **Comparing weights as text.** Ask: "Are 1, 1.0 and 1.000 the same weight? Are they the same text?" Let them run `same-weight-written-differently`.
- **Keeping one tag for each weight.** Ask: "Can two tags share a weight?" Let them run `mixed-ties`.
- **Forgetting the spaces around an entry.** Ask: "What is the tag when the header starts with a space?" Let them run `padded-entries`.

## Prerequisites

- Splitting a string and trimming spaces.
- Sorting a list by one part of each item.

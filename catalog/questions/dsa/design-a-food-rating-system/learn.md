## Pattern

Keep a separate ordering for each group, so that a question reads only the top of one group, and a change never forces a rescan.

## Key insight

A question needs one food from one cuisine. If each cuisine keeps its foods best first, the answer sits at the top. A rating change leaves the food's old entry behind, so when an entry reaches the top and its rating is no longer current, drop it and look at the next. Each entry is dropped at most once.

## Questions that lead there

1. What does a question actually need to read? How many foods is that in the worst case?
2. When one food's rating changes, how many places in your structure must you touch?
3. What happens to the old entry for that food? Can you find it cheaply?
4. Could you leave the old entry alone and check it only when it reaches the top?
5. How many entries can there be in total, and how many of them can you drop?

## Traps

- **Dropping the tie-break.** Two foods with the same rating need the smaller name. Let them run `all-equal-tie`.
- **Ignoring prefixes.** A name that is a prefix of another name comes first. Let them run `short-name-prefix`.
- **Trusting the top after a drop.** A food whose rating fell still has its old, higher entry. Let them run `stale-top`.

## Prerequisites

- Dictionaries (maps) and looking up a value by its key.
- Keeping a group in order by a key, so its best item is quick to reach.
- Checking something later, when it is needed, rather than at the moment it changes.

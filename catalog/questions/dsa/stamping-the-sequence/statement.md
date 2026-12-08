You are given two strings, stamp and target. You start with a row of question marks, one for each letter of target, so the row is all '?'.

In one press, you place the stamp over the row at any starting position where the whole stamp fits inside the row. Every spot the stamp covers takes the matching letter of stamp, even if a letter was already there. Question marks can be covered too.

Make the row equal to target using at most 10 times the length of target presses. Return the starting positions of your presses, in the order you made them. If the row cannot be made equal to target that way, return an empty list.

Several orders of presses can reach the same target. Any order that works is accepted.

## Constraints

- `1 <= stamp.length <= target.length <= 1000`
- stamp and target consist of lowercase English letters.

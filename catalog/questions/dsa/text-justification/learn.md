## Pattern

Greedy line filling, then a little arithmetic on the spare space. The work is in the bookkeeping, not in any clever search.

## Key insight

Once a line's words are chosen, its spare spaces are fixed. One division and one remainder spread them: every gap gets the even share, and the left gaps take the leftover. The last line and any single-word line are the exceptions, and they follow a different rule.

## Questions that lead there

1. Before any spacing, how many characters does a line with these words need?
2. How do you decide which words go on the current line?
3. A line has spare spaces and gaps. How many spaces does each gap get when they divide evenly?
4. What happens to the leftover spaces when they do not divide evenly, and which gap gets them?
5. Which line is different from the others, and what changes for it?

## Traps

- **Spreading the last line.** Ask: "What should the last line of a paragraph look like?" Let them run `last-line-trap`.
- **Giving the leftover to the right.** Ask: "The statement says which gaps get the extra space. Which ones?" Let them run `odd-spaces-trap`.
- **Leftover in one gap.** Ask: "If two spaces are left over, can both go in the same gap?" Let them run `two-extra-spaces`.
- **Dividing by zero gaps.** Ask: "How many gaps does a line with one word have?" Let them run `long-words-alone`.

## Prerequisites

- String building, and joining pieces with a repeated character.
- Integer division with a remainder.

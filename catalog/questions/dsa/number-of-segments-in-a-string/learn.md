## Pattern

A single pass that marks where each run of non-space characters starts.

## Key insight

A segment starts at a character that follows a space, or at the very start. You do not need to find the segment's end or store its text. One look at the previous character is enough.

## Questions that lead there

1. What should a run of several spaces count as?
2. What happens at the very start of the string? Does it have a character before it?
3. What happens after the last character?
4. As you walk the string, what do you need to remember about the character before the current one?
5. Which characters can ever begin a segment?
6. So how many checks do you make per character?

## Traps

- **Counting spaces.** Ask: "How many spaces does the string hold, and how many segments?" Let them run `lead-and-trail`.
- **Empty pieces.** Ask what the pieces look like between two spaces that touch. Let them run `double-space-gap`.
- **The empty string.** Ask what the answer is when there are no characters at all. Let them run `example-2`.

## Prerequisites

- Looping over the characters of a string.
- Keeping a flag from one step to the next.

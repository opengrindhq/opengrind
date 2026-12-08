## Pattern

Store data along the letters of each key, so that every prefix leads to one place that already holds its answer.

## Key insight

Every key that starts with a prefix sits below the single node that the prefix leads to. If each node keeps the total of everything below it, a prefix query only has to walk down to that node.

## Questions that lead there

1. If you scan every key on each sum, what does one sum cost?
2. Which keys are the ones a prefix matches? Where do they sit relative to each other?
3. If you walk down the prefix one letter at a time, where do you end up?
4. What should each stop on that walk remember? And what must change when a key is inserted again?
5. What should a sum return when the walk cannot continue?

## Traps

- **Only exact matches.** Ask: "Does the key ab count toward the sum for a?" Let them run `shared-prefix-many`.
- **Adding on overwrite.** Ask what the stored value is after a key is inserted twice. Let them run `overwrite-trap`.
- **Substring matches.** Ask whether a prefix can match a key that only contains it in the middle. Let them run `not-a-prefix`.
- **Prefix longer than the key.** Ask what a prefix of six letters does to a key of five. Let them run `longer-prefix-trap`.

## Prerequisites

- Walking a chain of links, one letter at a time.
- Keeping a total up to date when one value changes.

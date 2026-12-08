## Pattern

Match the text on each side of a wildcard, one side after the other.

## Key insight

The front part should match as early as possible, because that leaves the most room for the back part. Once the front part is placed, the back part only has to appear somewhere after it.

## Questions that lead there

1. What does the star stand for, and how long can that be?
2. Must the match cover the whole of s, or can it sit inside s?
3. Can the front part and the back part share a letter?
4. If the front part shows up in more than one place, which place helps the back part most?
5. Once you have placed the front part, what is left to check?

## Traps

- **Anchoring to the whole string.** Ask: "Does the match have to fill all of s?" Let them run `anchor-trap`.
- **Letting the parts overlap.** Ask whether the back part may start inside the front part. Let them run `overlap-trap`.
- **Searching for the back part from the start.** Ask where the back part is allowed to begin. Let them run `order-matters`.

## Prerequisites

- Substring search with a find operation.
- Splitting a string at a marker character.
- Why choosing the earliest match is safe when the later part has no link to it.

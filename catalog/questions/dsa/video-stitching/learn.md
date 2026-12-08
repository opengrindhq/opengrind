## Pattern

Cover a line from one end to the other, always extending the cover as far as the available pieces allow.

## Key insight

Clips overlap, so the next clip only needs to start before the current cover ends. Among those, the one that reaches furthest is never worse than the others, so each extension needs only the furthest reach.

## Questions that lead there

1. Which clips can cover the very start of the event? How far does the best one reach?
2. Once that clip ends, must the next one start exactly at that point?
3. Which clips start before the cover ends? Could any of them help?
4. If two clips both continue the cover, which one lets you cover the most ground with one more clip?
5. What does a reach that does not pass the current point tell you?
6. How many times does the cover need extending, and how much work is each extension?

## Traps

- **Starting exactly at the end.** Ask: "Do the clips have to meet end to end, or can they overlap?" Let them run `overlap-needed`.
- **Taking the first clip that fits.** Ask: "Could a later clip reach further from the same point?" Let them run `first-fit-trap`.

## Prerequisites

- Intervals as start and end pairs.
- Sweeping a line with a running maximum.

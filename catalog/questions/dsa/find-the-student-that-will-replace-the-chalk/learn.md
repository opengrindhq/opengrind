## Pattern

A cycle that repeats the same amount of work. Strip out the full repeats first, then look at what is left.

## Key insight

Every full trip around the class uses the same total chalk. So whether a student runs short depends only on what is left after the full trips. Remove them with one step, and the rest is a single scan.

## Questions that lead there

1. How many pieces does one full trip use? Work it out for the example.
2. If the class goes round 1,000 times, what is the total used? Can you get that without walking every student?
3. After the full trips are gone, how much is left? Is it more or less than one trip?
4. Walk the students once with that amount. When does the first student run short?
5. What should happen to a student who has exactly enough chalk?

## Traps

- **Going round only once.** Ask: "What if there is still more chalk than one trip after the first lap?" Let them run `wraps-many-times`.
- **Replacing a student who has exactly enough.** Ask: "Does a student who is left with nothing need to replace anything?" Let them run `exact-fit-trap`.

## Prerequisites

- Remainders, and what they mean for a repeating pattern.
- Single scans over an array with a running total.

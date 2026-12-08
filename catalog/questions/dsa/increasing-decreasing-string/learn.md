## Pattern

Keep a count for each kind of item, then take items from those counts in repeated sweeps.

## Key insight

A letter's count is the only thing that matters. Once you know how many copies of each letter remain, every sweep is a walk over the alphabet.

## Questions that lead there

1. What information about the string do you need to build the result?
2. In one climb, how many copies of each letter are taken?
3. When does a climb stop, and what starts the descent?
4. How many rounds can there be, and what makes the process end?
5. Why is sorting the letters a slower way to get the same result?

## Traps

- **Climbing only.** Ask: "What does the result look like if every round only goes up?" Let them run `aabb-trap`.
- **Taking one at a time.** Ask: "After the first smallest and the first largest, which letters are still waiting in the middle?" Let them run `abbc-trap`.
- **Going up only, with repeats.** Ask: "Does the descent ever take a letter that the climb left behind?" Let them run `xyzzy-trap`.

## Prerequisites

- Counting how often each character appears in a string.
- Looping over a fixed alphabet and checking each count.
- Building a result in order from pieces.

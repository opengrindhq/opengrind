## Pattern

Remainder tests on each input, where a special case overrides the general rule.

## Key insight

A year is leap if it is divisible by 4, except centuries, which are leap only when divisible by 400. Test the rule that overrides the others first, and the rest falls out.

## Questions that lead there

1. What makes a year leap in the simplest version of this rule?
2. Which years does that simple version get wrong? Name a century.
3. What extra condition do centuries need?
4. If a year is divisible by 400, does it also need the check for 4? Why or why not?
5. In which order should the checks run, so each year gets the right answer with the fewest conditions?

## Traps

- **Forgetting the 400 exception.** Ask what the rule says about a year divisible by 400. Let them run `leap-400-trap`.
- **Treating every multiple of 4 as leap.** Ask what happens to the centuries. Let them run `century-trap`.

## Prerequisites

- The remainder operator and what divisibility means.
- Reading a rule that has exceptions, and writing it as conditions.

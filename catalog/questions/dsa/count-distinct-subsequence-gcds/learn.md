## Pattern

Turn the question round: go through the possible answers, not the subsequences. Then visit the multiples of each one, as a sieve does.

## Key insight

A choice with GCD `d` holds only multiples of `d`. Take the GCD of every multiple of `d` in the array. If it is `d`, that choice works. If it is larger, every smaller choice shares the larger number too, so `d` never appears.

## Questions that lead there

1. Show `question`. What GCDs can you get from these three elements?
2. How many subsequences would 100,000 elements have? Could you list them?
3. How large can a GCD be, compared with the largest element? So how many possible answers are there?
4. Pick one candidate `d`. If a choice has GCD `d`, what must be true of every element in it?
5. Collect all of those elements and take their GCD. What do you know if it comes out as `d`?
6. What if it comes out larger than `d`? Could leaving some elements out bring it down to `d`? Show `scan-all`, then step through it.
7. In that picture, how many elements did each line read? How many did the line for 7 need?
8. How could you reach the multiples of `d` without reading the array? Show `step-by-d`, then step through it.
9. The line for 1 visits every cell. What about 2, 3 and 4? Roughly what do they add up to?

## Traps

- **Counting every divisor.** Ask which choice from 9 and 4 has GCD 2. Let them run `trap-two-apart`.
- **Forgetting single elements.** One element is a subsequence, and its GCD is itself. Let them run `single-one`.
- **Starting the running GCD at 1.** Then it can never be anything else. It must start at 0, since the GCD of 0 and any number is that number. Let them run `example-2`.
- **Stopping at the smallest element.** A GCD can be as large as the largest one. Let them run `example-1`.

## Prerequisites

- What the GCD of several numbers is, and a function that finds the GCD of two.
- Marking values in a list indexed by value.

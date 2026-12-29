## Pattern

Fix where a subarray starts and grow it to the right. Update one value for each new number, and leave the start once that value can never reach the target.

## Key insight

A longer subarray's LCM is always a multiple of the LCM we have now. So once that LCM doesn't divide k, no longer subarray from the same start can have an LCM of k.

## Questions that lead there

1. Show `question`. What is the LCM of 4 and 3? Why does the whole list have the same LCM?
2. How would you count these subarrays with no cleverness at all? Show `from-scratch`, then step through it.
3. Look at the cells of one row. Which numbers did we read again and again? What could we have kept?
4. If you know the LCM of a subarray, how do you take in one more number?
5. Now take 6 and 8, with k = 12. Which numbers do both of them divide? Show `shared-multiples` up to the shared multiples.
6. Where does 12 fall? Now show where k falls. If a third number joins, can a new shared dot appear?
7. So what can you say about every longer subarray from this start? What do you check to know it?
8. The 8 alone is smaller than 12. Is there still hope for it?
9. When the LCM equals k, should we leave this start too? Show `leave-early`, then step through it.

## Traps

- **Multiplying without dividing by the gcd.** Ask for the LCM of 2 and 4. Is it 8? Let them run `example-1`.
- **Using the greatest common divisor in place of the LCM.** Ask which number both 2 and 4 divide. Let them run `gcd-slip`.
- **Leaving a start at its first match.** Ask: "The LCM is k now. Can the next number leave it unchanged?" Let them run `example-2`.
- **Ending the whole search when one start fails.** Ask: "Does a start further right still hold that number?" Let them run `example-4`.
- **Keeping the old LCM when a new start begins.** Ask what the LCM should be before any number is taken in. Let them run `example-1`.
- **Walking on after the LCM stops dividing k.** The logic is still right, but the value keeps growing. Ask how large the LCM of hundreds of different numbers can get, and whether it fits in 64 bits.

## Prerequisites

- Nested loops over the starts and ends of subarrays.
- The greatest common divisor, and how it gives the LCM of two numbers.
- What it means for one number to divide another.

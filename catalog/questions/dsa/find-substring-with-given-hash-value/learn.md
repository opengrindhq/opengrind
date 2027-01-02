## Pattern

Rolling hash: a fixed-length window moves one place at a time, and its hash is updated, not worked out again.

## Key insight

When the window moves left, every letter that stays has its weight multiplied by the base. So take out the last letter's share, multiply the rest by the base, and add the new first letter. One update gives the next hash.

## Questions that lead there

1. Show `question`. With `power` 4, what does the first letter of `cab` weigh? The second? The third?
2. How would you find the answer with no cleverness? Show `every-window`, then step through it.
3. Windows 0 and 1 share the letters `a` and `b`. Why couldn't we reuse their shares as they were?
4. How many letters does that read when the string has 20,000 letters and `k` is 10,000?
5. Move a window one place left. What happens to the weight of a letter that stays? Show `weights`, first the window on the right, then one step left.
6. Every letter that stays changes in the same way. What single operation corrects all of them?
7. Which letter must come out first, and what does it weigh? What does the new letter weigh?
8. Show `roll`, then step through it. Before each step, ask for the new hash.
9. Window 3 matches. Why don't we return it?
10. What would we have to do to the weights if the window moved right? Can a remainder always be divided?

## Traps

- **Giving the first letter the largest weight.** Ask which letter weighs 1. Let them run `reversed-weights-trap`.
- **Returning the first match met from the right.** That is the latest start, not the earliest. Let them run `example-1`: it returns bag, not abb.
- **Taking out the letter's value without its weight.** Ask what the last letter added to the old hash. Let them run `example-1`.
- **A remainder below zero in C++, Java or JavaScript.** Ask what 4 − 5 should become. Let them run `example-1`.
- **Products that don't fit in 32 bits.** Ask how large a remainder times the base can get. Let them run `value-limits` in C++ or Java.

## Prerequisites

- Remainders: adding and multiplying can be done on remainders, and the final remainder is the same.
- Powers of a number.
- Reading a string by position.

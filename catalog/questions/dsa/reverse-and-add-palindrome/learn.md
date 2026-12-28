## Pattern

Simulation: follow the rules one step at a time, and check every way the process can end, in the right order.

## Key insight

The reversed number does two jobs. If it matches the current number, we are done. If not, it is what we add. Each new sum must pass the limit check before anything else looks at it.

## Questions that lead there

1. Show `question`. What do you add to 57, and what do you get?
2. How can you tell whether a number is a palindrome? What do you have to work out for that?
3. If it isn't one, what do you need next? Do you already have it? Show `until-same`, then step through it.
4. What is 10 reversed, and what is it worth as a number?
5. What if `n` is a palindrome before you add anything?
6. Must a palindrome always come? What ends the process if none does?
7. You have just made a new sum. Which do you check first, the limit or the palindrome? Show `over-limit`, then step through it.
8. What would the code return without the limit check? Show `no-line`, then step through it.
9. The 1000th addition gives a palindrome. Is that a success?

## Traps

- **No limit check.** The sums go on past the limit until a palindrome turns up. Let them run `overflow-trap`.
- **Palindrome first, limit second.** A sum above the limit that is also a palindrome gets returned. Let them run `example-4`.
- **Adding before the first check.** A number that is already a palindrome gets an addition it doesn't need. Let them run `already-palindrome`.
- **A 32-bit number in C++ or Java.** A sum above the limit wraps round to a small number and slips under the check. Let them run `example-4` with that type.

## Prerequisites

- A loop with more than one way out.
- Turning a number into text and back.

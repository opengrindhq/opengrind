## Pattern

Divide by hand, one digit at a time, and watch for a state that comes back.

## Key insight

The next digit depends only on the amount left over. So once an amount left over comes back, the digits from its first place repeat forever. Remember where each amount first appeared, and the repeat is found.

## Questions that lead there

1. Write 7 over 12 as digits on paper. What is the first digit after the point, and how did you get it?
2. What decides the digit after that? Does it depend on the digits before it, or on something else?
3. Can the same amount left over come back? What happens to the digits after that?
4. How could you tell, in the middle of dividing, that you have seen an amount before?
5. Where should the open parenthesis go, and where does a leftover of zero leave you?

## Traps

- **Signs.** A negative denominator makes the answer negative as well. Ask what the sign depends on. Let them run `negative-denominator`.
- **Equal digits.** Two 6s in a row do not start a repeat. Ask what actually repeats. Let them run `one-sixth`.
- **Zeros before the repeat.** The zeros after the point belong outside the parentheses. Let them run `one-three-hundredth`.
- **A repeat that starts late.** The block can start after the first digit. Let them run `five-sixty-sixths`.

## Prerequisites

- Integer division and the leftover after it.
- Hash maps: looking up a key in about one step.
- Handling negative numbers and the 32-bit range.

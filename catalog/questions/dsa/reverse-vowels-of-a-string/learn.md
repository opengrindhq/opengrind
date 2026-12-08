## Pattern

Two pointers from opposite ends, each one skipping letters that are not part of the pattern, then swapping what they stop on.

## Key insight

Only the vowels move, and they only need to swap with each other. Two pointers that stop on vowels and swap them, working inward, put every vowel in its reversed place in one pass.

## Questions that lead there

1. Which characters have to move, and which can stay where they are?
2. If you wrote down only the vowels, what would you do to them?
3. Where should the first vowel end up? Where should the last one end up?
4. When two vowels are swapped, what happens to the pointers next?
5. What happens if a pointer stops on a consonant?

## Traps

- **Missing upper-case vowels.** Ask: "Is `O` a vowel here?" Let them run `uppercase-vowels-trap`.
- **Sorting the vowels.** Ask: "Is the order reversed, or sorted?" Let them run `gate-trap`.
- **Losing the original order.** Let them run `vowel-order-trap` and ask what each vowel should become.

## Prerequisites

- Strings as sequences of characters, and how to swap two positions in an array.
- Two pointers that move toward each other.

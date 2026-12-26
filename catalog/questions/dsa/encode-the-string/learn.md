## Pattern

Letter-by-letter mapping: each letter written depends only on the letter read at the same index.

## Key insight

One question decides everything about a letter: is it a vowel? Ask it first, for every letter, and the ends of the alphabet look after themselves. `a` is a vowel, so it moves forward. `z` is not, so it moves back. No move ever leaves the alphabet, so no letter wraps.

## Questions that lead there

1. Does the letter you write depend on the letters around it? Show `question`.
2. Which letters are vowels, and is your list complete?
3. Which way does each kind of letter move? Show `walk`, then step through it. Before each step, ask for the letter that turns green.
4. Which letters could leave the alphabet, and which way would they have to move? Show `ends` and step through it.
5. What goes wrong if the vowel list is short, or if you ask about the ends first? After they have run the tests in the traps, step through `missing-u` and `wrap-too-soon`.
6. How much work does one letter need, and how do you build the answer without copying it each time?

## Traps

- **Leaving a vowel out.** Ask: "Which letters did you list as vowels?" Let them run `single-u`.
- **Asking about the ends first.** Ask: "Which rule do you ask first when you read an a?" Let them run `az-pair`.
- **Moving z forward.** Ask: "Is z a vowel?" Let them run `single-z`.
- **Moving a back.** Ask: "Is a a vowel?" Let them run `all-a-run`.

## Prerequisites

- Reading a string one letter at a time.
- Turning a letter into its place in the alphabet, and a place back into a letter.

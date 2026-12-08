## Pattern

Check each candidate against a longer string by walking that string once, keeping a pointer into the candidate. Then choose among the candidates that pass with a tie-break rule.

## Key insight

To delete letters and keep the rest in order, you only need to match the word's letters in order. Taking the first match of each letter is always safe, so one walk over `s` settles the whole word.

## Questions that lead there

1. How would you check one word against s?
2. As you read s, when should the word's pointer move?
3. Why is it safe to take the first match you find?
4. Two words are both made and have the same length. Which do you keep?
5. What do you return when no word can be made?

## Traps

- **Letters present, order ignored.** Ask whether you can read the word from s in order. Let them run `order-trap`.
- **First in the dictionary on a tie.** Ask which word the problem wants when two are equally long. Let them run `tie-alphabet`.

## Prerequisites

- Walking a string with one pointer and moving a second pointer on matches.
- Comparing strings alphabetically.

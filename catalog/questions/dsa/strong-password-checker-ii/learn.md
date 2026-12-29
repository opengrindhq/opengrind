## Pattern

One walk over a string with flags. Each flag remembers whether a kind of character has appeared, and each character is compared with the one before it.

## Key insight

A kind that has appeared can't be undone, so one true or false per kind is enough. The repeat rule needs only the character just before. So one walk can check both.

## Questions that lead there

1. Show `question`. How many rules must fail for the answer to be false?
2. Which rule can you check without reading any character?
3. To know that a digit appears somewhere, what do you need to remember as you read?
4. Can a later character turn that answer back to false? Show `kinds`, then step through it.
5. In that picture, when do you know for sure that uppercase is missing?
6. Which rule looks at two characters side by side? How many such pairs do 10 characters have?
7. Show `last-pair`, then step through it. Which pair does this loop never compare?
8. Both walks read the same characters. What would one walk have to remember to do both jobs?
9. What should happen at the first character, which has nothing before it? Show `one-pass`, then step through it.
10. Which finding lets you stop at once, and which must wait for the end? Show `stops-early`, then step through it.

## Traps

- **Stopping one pair early.** Ask: "Which two characters does your last comparison look at?" Let them run `double-at-end`.
- **Saying true as soon as all four kinds have appeared.** Ask what could still go wrong further on. Let them run `double-at-end` again.
- **Counting any symbol as special.** Ask what the code does with a tilde. Let them run `special-outside-set`.
- **Asking for more than 8 characters.** Ask whether a password of exactly 8 is long enough. Let them run `eight-ok`.
- **Refusing a character that appears twice anywhere.** The rule is only about neighbours. Let them run `repeats-not-adjacent`.
- **Ignoring case when comparing neighbours.** Ask whether a small letter and its capital are the same character. Let them run `case-differs-pairs`.

## Prerequisites

- Looping over the characters of a string by position.
- Telling a lowercase letter, an uppercase letter and a digit apart.
- Joining conditions with "and".

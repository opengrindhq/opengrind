## Pattern

Sort each item into one of a few groups as you read it, and keep a count for each group.

## Key insight

Every character is in exactly one of the three groups, so it raises exactly one count. Test for a space first. In lower case, five vowels cover both cases. Any letter left over is a consonant.

## Questions that lead there

1. Show `question`. Take one character. How many of the three groups can it belong to?
2. You could read the string once for vowels, once for consonants and once for spaces. What gets repeated?
3. What do you need to remember about the characters already read? Show `walk`, then step through it.
4. Is a capital A in a different group from a lower-case a? What does code that tests letters as written do? Show `capitals`, then step through it.
5. Which letters does the statement list as vowels? Where does that leave y? Show `y-counted`, then step through it.
6. The consonants are whatever is left over. What has to be ruled out before that is true?
7. What should the three counts add up to?

## Traps

- **Testing letters as written.** Ask: "Is a capital A among a, e, i, o, u in your code?" Let them run `mixed-case-vowels`.
- **Counting y as a vowel.** Ask: "Which letters does the statement list?" Let them run `only-y`.
- **Counting a space as a consonant.** Ask: "Do your three counts add up to the length?" Let them run `padded-spaces`.

## Prerequisites

- Looping over the characters of a string.
- Using if and else to choose one of several groups.
- Changing a letter to lower case.
